namespace VejleProcurement.Application.Screening;

public sealed class ScreeningTaskSummaryService(IScreeningWorkflowStore store)
{
    public async Task<IReadOnlyList<ScreeningTaskSummaryDto>> GetForCaseAsync(
        Guid caseId,
        CancellationToken cancellationToken)
    {
        var tasks = await store.GetTasksForCaseAsync(caseId, cancellationToken);

        return tasks
            .OrderBy(task => task.DueDateUtc)
            .ThenBy(task => task.Role)
            .Select(task => new ScreeningTaskSummaryDto(
                task.Role.ToString(),
                task.Title,
                task.DueDateUtc,
                task.Checklist
                    .Where(item => item.IsRequired)
                    .Select(item => item.Text)
                    .ToArray()))
            .ToArray();
    }
}

public sealed record ScreeningTaskSummaryDto(
    string Role,
    string Title,
    DateTimeOffset DueDateUtc,
    IReadOnlyList<string> RequiredChecklistItems);
