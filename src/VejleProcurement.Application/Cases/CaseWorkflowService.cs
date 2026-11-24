using VejleProcurement.Application.Time;
using VejleProcurement.Domain.Enums;

namespace VejleProcurement.Application.Cases;

public sealed class CaseWorkflowService(ICaseWorkflowStore store, IClock clock)
{
    public async Task<CaseWorkflowResult> MarkInformationSuppliedAsync(
        Guid caseId,
        CancellationToken cancellationToken)
    {
        var procurementCase = await store.GetCaseForUpdateAsync(caseId, cancellationToken);
        if (procurementCase is null)
        {
            return CaseWorkflowResult.ValidationFailed("caseId", "The procurement case was not found.");
        }

        if (procurementCase.Status != CaseStatus.WaitingForInformation)
        {
            return CaseWorkflowResult.ValidationFailed("status", "Only a case waiting for information can resume its workflow.");
        }

        var informationRequest = procurementCase.History
            .Where(historyEvent => historyEvent.EventType == "InformationRequested")
            .OrderByDescending(historyEvent => historyEvent.OccurredAtUtc)
            .FirstOrDefault();
        if (informationRequest is null)
        {
            return CaseWorkflowResult.ValidationFailed("history", "The information request could not be identified.");
        }

        var now = clock.UtcNow;
        if (informationRequest.ActorRole == nameof(GovernanceRole.Architect))
        {
            procurementCase.ResumeScreening(now);
        }
        else
        {
            var tasks = await store.GetTasksForCaseForUpdateAsync(caseId, cancellationToken);
            foreach (var task in tasks.Where(task => task.Status == GovernanceTaskStatus.WaitingForInformation))
            {
                task.ResumeAfterInformation();
            }

            procurementCase.ResumeGovernanceReview(now);
        }

        await store.AddCaseHistoryEventAsync(procurementCase.History.Last(), cancellationToken);
        await store.SaveChangesAsync(cancellationToken);
        return CaseWorkflowResult.Success(procurementCase.Status);
    }

    public async Task<CaseWorkflowResult> CloseAsync(Guid caseId, CancellationToken cancellationToken)
    {
        var procurementCase = await store.GetCaseForUpdateAsync(caseId, cancellationToken);
        if (procurementCase is null)
        {
            return CaseWorkflowResult.ValidationFailed("caseId", "The procurement case was not found.");
        }

        if (procurementCase.Status != CaseStatus.ReadyToClose)
        {
            return CaseWorkflowResult.ValidationFailed("status", "Only a case ready to close can be closed.");
        }

        procurementCase.Close(clock.UtcNow);
        await store.AddCaseHistoryEventAsync(procurementCase.History.Last(), cancellationToken);
        await store.SaveChangesAsync(cancellationToken);
        return CaseWorkflowResult.Success(procurementCase.Status);
    }
}

public sealed record CaseWorkflowResult(
    CaseStatus? Status,
    IReadOnlyDictionary<string, string[]> Errors)
{
    public bool IsSuccess => Errors.Count == 0;

    public static CaseWorkflowResult Success(CaseStatus status)
        => new(status, new Dictionary<string, string[]>());

    public static CaseWorkflowResult ValidationFailed(string field, string error)
        => new(null, new Dictionary<string, string[]> { [field] = [error] });
}
