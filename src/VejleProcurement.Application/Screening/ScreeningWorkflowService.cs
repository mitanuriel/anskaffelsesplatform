using VejleProcurement.Application.Time;
using VejleProcurement.Domain.Configuration;
using VejleProcurement.Domain.Entities;
using VejleProcurement.Domain.Enums;
using VejleProcurement.Domain.Rules;

namespace VejleProcurement.Application.Screening;

public sealed class ScreeningWorkflowService(
    IScreeningWorkflowStore store,
    IClock clock)
{
    public async Task<ScreeningWorkflowResult> StartAsync(Guid caseId, CancellationToken cancellationToken)
    {
        var procurementCase = await store.GetCaseForUpdateAsync(caseId, cancellationToken);
        if (procurementCase is null)
        {
            return ScreeningWorkflowResult.ValidationFailed("caseId", "The procurement case was not found.");
        }

        var session = await store.GetSessionForUpdateAsync(caseId, cancellationToken);
        if (session is not null)
        {
            return ScreeningWorkflowResult.Success(await ToDtoAsync(session, cancellationToken));
        }

        if (procurementCase.Status != CaseStatus.Submitted)
        {
            return ScreeningWorkflowResult.ValidationFailed("status", "Only a submitted case can start screening.");
        }

        var now = clock.UtcNow;
        procurementCase.StartScreening(now);
        await store.AddCaseHistoryEventAsync(procurementCase.History.Last(), cancellationToken);
        session = new ScreeningSession(Guid.NewGuid(), caseId, now);
        await store.AddSessionAsync(session, cancellationToken);
        await store.SaveChangesAsync(cancellationToken);

        return ScreeningWorkflowResult.Success(await ToDtoAsync(session, cancellationToken));
    }

    public async Task<ScreeningWorkflowResult> SaveAnswersAsync(
        Guid caseId,
        SaveScreeningAnswersCommand command,
        CancellationToken cancellationToken)
    {
        var session = await store.GetSessionForUpdateAsync(caseId, cancellationToken);
        if (session is null)
        {
            return ScreeningWorkflowResult.ValidationFailed("screening", "Start screening before saving answers.");
        }

        if (command.Answers is null || command.Answers.Count == 0)
        {
            return ScreeningWorkflowResult.ValidationFailed("answers", "At least one answer is required.");
        }

        var questions = await store.GetActiveQuestionsAsync(cancellationToken);
        var knownKeys = questions.Select(question => question.Key).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var invalidAnswer = command.Answers.FirstOrDefault(answer =>
            string.IsNullOrWhiteSpace(answer.QuestionKey) ||
            string.IsNullOrWhiteSpace(answer.Value) ||
            !knownKeys.Contains(answer.QuestionKey));

        if (invalidAnswer is not null)
        {
            return ScreeningWorkflowResult.ValidationFailed(
                "answers",
                "Each answer must use an active question key and a non-empty value.");
        }

        try
        {
            var existingAnswerIds = session.Answers.Select(answer => answer.Id).ToHashSet();
            session.SaveAnswers(
                command.Answers.Select(answer => new ScreeningAnswerInput(
                    answer.QuestionKey!,
                    answer.Value!,
                    answer.Comment)),
                clock.UtcNow);

            foreach (var newResponse in session.Answers.Where(answer => !existingAnswerIds.Contains(answer.Id)))
            {
                await store.AddScreeningResponseAsync(newResponse, cancellationToken);
            }
        }
        catch (InvalidOperationException exception)
        {
            return ScreeningWorkflowResult.ValidationFailed("screening", exception.Message);
        }

        await store.SaveChangesAsync(cancellationToken);
        return ScreeningWorkflowResult.Success(ToDto(session, questions));
    }

    public async Task<ScreeningWorkflowResult> CompleteAsync(Guid caseId, CancellationToken cancellationToken)
    {
        var procurementCase = await store.GetCaseForUpdateAsync(caseId, cancellationToken);
        if (procurementCase is null)
        {
            return ScreeningWorkflowResult.ValidationFailed("caseId", "The procurement case was not found.");
        }

        var session = await store.GetSessionForUpdateAsync(caseId, cancellationToken);
        if (session is null)
        {
            return ScreeningWorkflowResult.ValidationFailed("screening", "Start screening before completing it.");
        }

        var questions = await store.GetActiveQuestionsAsync(cancellationToken);
        var now = clock.UtcNow;
        try
        {
            session.Complete(questions.Where(question => question.IsActive).Select(question => question.Key), now);
        }
        catch (InvalidOperationException exception)
        {
            return ScreeningWorkflowResult.ValidationFailed("answers", exception.Message);
        }

        var existingTasks = await store.GetTasksForCaseAsync(caseId, cancellationToken);
        var rules = await store.GetRoutingRulesAsync(cancellationToken);
        var plannedTasks = ScreeningTaskPlanner.Plan(
            session.Answers.Select(answer => new ScreeningAnswer(answer.QuestionKey, answer.Value, answer.Comment)),
            rules,
            existingTasks.Select(task => task.RuleKey).ToHashSet(StringComparer.OrdinalIgnoreCase));

        foreach (var plannedTask in plannedTasks)
        {
            var governanceTask = new GovernanceTask(
                Guid.NewGuid(),
                caseId,
                plannedTask.RuleKey,
                plannedTask.Role,
                plannedTask.Title,
                now.AddDays(plannedTask.DueDays),
                [new ChecklistItem(Guid.NewGuid(), plannedTask.ChecklistItemText, isRequired: true)]);
            await store.AddGovernanceTaskAsync(governanceTask, cancellationToken);
        }

        if (procurementCase.Status == CaseStatus.Screening)
        {
            procurementCase.CompleteScreening(
                hasOpenGovernanceTasks: existingTasks.Any(task => task.Status != GovernanceTaskStatus.Completed) || plannedTasks.Count > 0,
                now);
            await store.AddCaseHistoryEventAsync(procurementCase.History.Last(), cancellationToken);
        }

        await store.SaveChangesAsync(cancellationToken);
        return ScreeningWorkflowResult.Success(ToDto(session, questions));
    }

    public async Task<ScreeningWorkflowResult> RequestInformationAsync(Guid caseId, CancellationToken cancellationToken)
    {
        var procurementCase = await store.GetCaseForUpdateAsync(caseId, cancellationToken);
        if (procurementCase is null)
        {
            return ScreeningWorkflowResult.ValidationFailed("caseId", "The procurement case was not found.");
        }

        var session = await store.GetSessionForUpdateAsync(caseId, cancellationToken);
        if (session is null)
        {
            return ScreeningWorkflowResult.ValidationFailed("screening", "Start screening before requesting information.");
        }

        if (procurementCase.Status != CaseStatus.Screening)
        {
            return ScreeningWorkflowResult.ValidationFailed("status", "Only a case in screening can request information from the Applicant.");
        }

        procurementCase.MarkWaitingForInformation(nameof(GovernanceRole.Architect), clock.UtcNow);
        await store.AddCaseHistoryEventAsync(procurementCase.History.Last(), cancellationToken);
        await store.SaveChangesAsync(cancellationToken);

        return ScreeningWorkflowResult.Success(await ToDtoAsync(session, cancellationToken));
    }

    public async Task<ScreeningWorkflowResult> GetAsync(Guid caseId, CancellationToken cancellationToken)
    {
        var session = await store.GetSessionForUpdateAsync(caseId, cancellationToken);
        if (session is null)
        {
            return ScreeningWorkflowResult.ValidationFailed("screening", "No screening has started for this case.");
        }

        return ScreeningWorkflowResult.Success(await ToDtoAsync(session, cancellationToken));
    }

    private async Task<ScreeningSessionDto> ToDtoAsync(ScreeningSession session, CancellationToken cancellationToken)
        => ToDto(session, await store.GetActiveQuestionsAsync(cancellationToken));

    private static ScreeningSessionDto ToDto(
        ScreeningSession session,
        IReadOnlyList<ScreeningQuestion> questions)
        => new(
            session.CaseId,
            session.StartedAtUtc,
            session.CompletedAtUtc,
            questions.OrderBy(question => question.SortOrder)
                .Select(question => new ScreeningQuestionDto(
                    question.Key,
                    question.Text,
                    question.SortOrder,
                    question.IsActive))
                .ToArray(),
            session.Answers.OrderBy(answer => answer.QuestionKey)
                .Select(answer => new ScreeningAnswerDto(
                    answer.QuestionKey,
                    answer.Value,
                    answer.Comment,
                    answer.SavedAtUtc))
                .ToArray());
}
