using VejleProcurement.Domain.Enums;

namespace VejleProcurement.Domain.Entities;

public sealed record CaseHistoryEvent(
    DateTimeOffset OccurredAtUtc,
    string EventType,
    CaseStatus? PreviousStatus,
    CaseStatus NewStatus,
    string ActorRole);
