using VejleProcurement.Domain.Enums;

namespace VejleProcurement.Application.Tasks;

public sealed record GovernanceTaskDto(
    Guid Id,
    GovernanceRole Role,
    string Title,
    GovernanceTaskStatus Status,
    DateTimeOffset DueDateUtc,
    IReadOnlyList<ChecklistItemDto> Checklist);

public sealed record ChecklistItemDto(Guid Id, string Text, bool IsRequired, bool IsComplete);

public sealed record TaskWorkflowResult(
    GovernanceTaskDto? Task,
    IReadOnlyDictionary<string, string[]> Errors)
{
    public bool IsSuccess => Errors.Count == 0;

    public static TaskWorkflowResult Success(GovernanceTaskDto task)
        => new(task, new Dictionary<string, string[]>());

    public static TaskWorkflowResult ValidationFailed(string field, string error)
        => new(null, new Dictionary<string, string[]> { [field] = [error] });
}
