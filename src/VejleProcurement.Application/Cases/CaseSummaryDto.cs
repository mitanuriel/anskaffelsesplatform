using VejleProcurement.Domain.Enums;

namespace VejleProcurement.Application.Cases;

public sealed record CaseSummaryDto(
    Guid Id,
    string CaseNumber,
    CaseStatus Status,
    string SystemName,
    string? NextResponsibleRole,
    int OpenTaskCount);
