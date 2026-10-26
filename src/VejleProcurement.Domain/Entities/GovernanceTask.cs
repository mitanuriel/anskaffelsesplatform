using VejleProcurement.Domain.Enums;

namespace VejleProcurement.Domain.Entities;

public sealed class GovernanceTask
{
    private readonly List<ChecklistItem> _checklist;

    public GovernanceTask(
        Guid id,
        Guid caseId,
        string ruleKey,
        GovernanceRole role,
        string title,
        DateTimeOffset dueDateUtc,
        IEnumerable<ChecklistItem> checklist)
    {
        if (string.IsNullOrWhiteSpace(ruleKey)) throw new ArgumentException("Rule key is required.", nameof(ruleKey));
        if (string.IsNullOrWhiteSpace(title)) throw new ArgumentException("Task title is required.", nameof(title));

        Id = id;
        CaseId = caseId;
        RuleKey = ruleKey;
        Role = role;
        Title = title;
        DueDateUtc = dueDateUtc;
        _checklist = checklist.ToList();
        Status = GovernanceTaskStatus.Open;
    }

    public Guid Id { get; }
    public Guid CaseId { get; }
    public string RuleKey { get; }
    public GovernanceRole Role { get; }
    public string Title { get; }
    public DateTimeOffset DueDateUtc { get; }
    public GovernanceTaskStatus Status { get; private set; }
    public IReadOnlyList<ChecklistItem> Checklist => _checklist;
    public DateTimeOffset? CompletedAtUtc { get; private set; }

    public void Complete(DateTimeOffset completedAtUtc)
    {
        if (Status == GovernanceTaskStatus.Completed)
        {
            return;
        }

        if (_checklist.Any(item => item.IsRequired && !item.IsComplete))
        {
            throw new InvalidOperationException("All required checklist items must be completed before the task can be completed.");
        }

        Status = GovernanceTaskStatus.Completed;
        CompletedAtUtc = completedAtUtc;
    }
}
