namespace VejleProcurement.Application.Cases;

public sealed record CreateProcurementCaseCommand(
    string? ApplicantInitials,
    string? SystemName,
    string? Purpose,
    string? DepartmentLocation = null,
    string? Supplier = null,
    string? DataCategories = null,
    decimal? Budget = null,
    string? Timeline = null);
