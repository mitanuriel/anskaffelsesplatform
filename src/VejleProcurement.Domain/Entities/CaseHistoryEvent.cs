using VejleProcurement.Domain.Enums;

namespace VejleProcurement.Domain.Entities;

public sealed class CaseHistoryEvent
{
    public CaseHistoryEvent(
        Guid id,
        DateTimeOffset occurredAtUtc,
        string eventType,
        CaseStatus? previousStatus,
        CaseStatus newStatus,
        string actorRole)
    {
        Id = id;
        OccurredAtUtc = occurredAtUtc;
        EventType = eventType;
        PreviousStatus = previousStatus;
        NewStatus = newStatus;
        ActorRole = actorRole;
    }

    public Guid Id { get; }
    public DateTimeOffset OccurredAtUtc { get; }
    public string EventType { get; }
    public CaseStatus? PreviousStatus { get; }
    public CaseStatus NewStatus { get; }
    public string ActorRole { get; }
}
