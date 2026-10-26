namespace VejleProcurement.Application.Cases;

public sealed record CaseSubmissionResult(
    CaseSummaryDto? Case,
    IReadOnlyDictionary<string, string[]> Errors)
{
    public bool IsSuccess => Errors.Count == 0;

    public static CaseSubmissionResult ValidationFailed(IReadOnlyDictionary<string, string[]> errors)
        => new(null, errors);

    public static CaseSubmissionResult Submitted(CaseSummaryDto procurementCase)
        => new(procurementCase, new Dictionary<string, string[]>());
}
