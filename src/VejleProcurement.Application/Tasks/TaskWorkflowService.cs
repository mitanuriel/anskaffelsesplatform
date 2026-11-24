using VejleProcurement.Application.Time;
using VejleProcurement.Domain.Entities;
using VejleProcurement.Domain.Enums;

namespace VejleProcurement.Application.Tasks;

public sealed class TaskWorkflowService(ITaskWorkflowStore store, IClock clock)
{
    public async Task<IReadOnlyList<GovernanceTaskDto>> GetOpenQueueAsync(
        GovernanceRole role,
        CancellationToken cancellationToken)
    {
        var tasks = await store.GetOpenTasksForRoleAsync(role, cancellationToken);
        return tasks.Select(ToDto).ToArray();
    }

    public async Task<TaskWorkflowResult> MarkChecklistItemCompleteAsync(
        Guid taskId,
        Guid checklistItemId,
        CancellationToken cancellationToken)
    {
        var task = await store.GetTaskForUpdateAsync(taskId, cancellationToken);
        if (task is null)
        {
            return TaskWorkflowResult.ValidationFailed("taskId", "The governance task was not found.");
        }

        var checklistItem = task.Checklist.SingleOrDefault(item => item.Id == checklistItemId);
        if (checklistItem is null)
        {
            return TaskWorkflowResult.ValidationFailed("checklistItemId", "The checklist item was not found for this task.");
        }

        if (task.Status != GovernanceTaskStatus.Open)
        {
            return TaskWorkflowResult.ValidationFailed("status", "Only an open governance task can update its checklist.");
        }

        checklistItem.MarkComplete();
        await store.SaveChangesAsync(cancellationToken);

        return TaskWorkflowResult.Success(ToDto(task));
    }

    public async Task<TaskWorkflowResult> RequestInformationAsync(Guid taskId, CancellationToken cancellationToken)
    {
        var task = await store.GetTaskForUpdateAsync(taskId, cancellationToken);
        if (task is null)
        {
            return TaskWorkflowResult.ValidationFailed("taskId", "The governance task was not found.");
        }

        var procurementCase = await store.GetCaseForUpdateAsync(task.CaseId, cancellationToken);
        if (procurementCase is null)
        {
            return TaskWorkflowResult.ValidationFailed("caseId", "The procurement case was not found.");
        }

        if (procurementCase.Status != CaseStatus.GovernanceReview)
        {
            return TaskWorkflowResult.ValidationFailed("status", "Only a case in governance review can request information from the Applicant.");
        }

        try
        {
            task.RequestInformation();
            procurementCase.MarkWaitingForInformation(task.Role.ToString(), clock.UtcNow);
        }
        catch (InvalidOperationException exception)
        {
            return TaskWorkflowResult.ValidationFailed("status", exception.Message);
        }

        await store.AddCaseHistoryEventAsync(procurementCase.History.Last(), cancellationToken);
        await store.SaveChangesAsync(cancellationToken);
        return TaskWorkflowResult.Success(ToDto(task));
    }

    public async Task<TaskWorkflowResult> CompleteAsync(Guid taskId, CancellationToken cancellationToken)
    {
        var task = await store.GetTaskForUpdateAsync(taskId, cancellationToken);
        if (task is null)
        {
            return TaskWorkflowResult.ValidationFailed("taskId", "The governance task was not found.");
        }

        try
        {
            task.Complete(clock.UtcNow);
        }
        catch (InvalidOperationException exception)
        {
            return TaskWorkflowResult.ValidationFailed("checklist", exception.Message);
        }

        var procurementCase = await store.GetCaseForUpdateAsync(task.CaseId, cancellationToken);
        if (procurementCase is null)
        {
            return TaskWorkflowResult.ValidationFailed("caseId", "The procurement case was not found.");
        }

        var caseTasks = await store.GetTasksForCaseAsync(task.CaseId, cancellationToken);
        if (procurementCase.Status == CaseStatus.GovernanceReview &&
            caseTasks.All(caseTask => caseTask.Status == GovernanceTaskStatus.Completed))
        {
            procurementCase.MarkReadyToClose(clock.UtcNow);
            await store.AddCaseHistoryEventAsync(procurementCase.History.Last(), cancellationToken);
        }

        await store.SaveChangesAsync(cancellationToken);
        return TaskWorkflowResult.Success(ToDto(task));
    }

    private static GovernanceTaskDto ToDto(GovernanceTask task)
        => new(
            task.Id,
            task.Role,
            task.Title,
            task.Status,
            task.DueDateUtc,
            task.Checklist
                .Select(item => new ChecklistItemDto(item.Id, item.Text, item.IsRequired, item.IsComplete))
                .ToArray());
}
