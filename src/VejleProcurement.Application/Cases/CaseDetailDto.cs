using VejleProcurement.Domain.Enums;
using VejleProcurement.Application.Tasks;

namespace VejleProcurement.Application.Cases;

public sealed record CaseDetailDto(
    Guid Id,
    string CaseNumber,
    CaseStatus Status,
    string SystemName,
    string ApplicantInitials,
    string Purpose,
    string? DepartmentLocation,
    string? Supplier,
    string? DataCategories,
    decimal? Budget,
    string? Timeline,
    string? NextResponsibleRole,
    int OpenTaskCount,
    IReadOnlyList<GovernanceTaskDto> Tasks,
    IReadOnlyList<CaseHistoryEventDto> History);

public sealed record CaseHistoryEventDto(
    DateTimeOffset OccurredAtUtc,
    string EventType,
    CaseStatus? PreviousStatus,
    CaseStatus NewStatus,
    string ActorRole);
