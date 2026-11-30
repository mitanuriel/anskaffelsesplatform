using System.Text.RegularExpressions;
using VejleProcurement.Application.Time;
using VejleProcurement.Domain.Entities;

namespace VejleProcurement.Application.Cases;

public sealed class CaseSubmissionService(
    IProcurementCaseStore caseStore,
    ICaseNumberGenerator caseNumberGenerator,
    IClock clock)
{
    private static readonly Regex ApplicantInitialsPattern = new(
        @"\A\p{L}+(?:[ .-]\p{L}+)*\.?\z",
        RegexOptions.CultureInvariant);

    public async Task<CaseSubmissionResult> SubmitAsync(
        CreateProcurementCaseCommand command,
        CancellationToken cancellationToken)
    {
        var errors = Validate(command);
        if (errors.Count > 0)
        {
            return CaseSubmissionResult.ValidationFailed(errors);
        }

        var createdAtUtc = clock.UtcNow;
        var procurementCase = new ProcurementCase(
            Guid.NewGuid(),
            caseNumberGenerator.Create(createdAtUtc),
            command.ApplicantInitials!,
            command.SystemName!,
            command.Purpose!,
            createdAtUtc,
            command.DepartmentLocation,
            command.Supplier,
            command.DataCategories,
            command.Budget,
            command.Timeline);

        procurementCase.Submit(createdAtUtc);
        await caseStore.AddAsync(procurementCase, cancellationToken);
        await caseStore.SaveChangesAsync(cancellationToken);

        return CaseSubmissionResult.Submitted(new CaseSummaryDto(
            procurementCase.Id,
            procurementCase.CaseNumber,
            procurementCase.Status,
            procurementCase.SystemName,
            "Architect",
            0));
    }

    private static Dictionary<string, string[]> Validate(CreateProcurementCaseCommand command)
    {
        var errors = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);
        AddRequiredError(errors, nameof(command.ApplicantInitials), command.ApplicantInitials, "Applicant initials are required.");
        AddRequiredError(errors, nameof(command.SystemName), command.SystemName, "System name is required.");
        AddRequiredError(errors, nameof(command.Purpose), command.Purpose, "Purpose is required.");

        if (!string.IsNullOrWhiteSpace(command.ApplicantInitials)
            && !ApplicantInitialsPattern.IsMatch(command.ApplicantInitials))
        {
            errors[nameof(command.ApplicantInitials)] = ["Applicant initials may contain letters, spaces, periods, and hyphens only."];
        }

        if (command.Budget is < 0)
        {
            errors[nameof(command.Budget)] = ["Budget cannot be negative."];
        }

        return errors;
    }

    private static void AddRequiredError(
        IDictionary<string, string[]> errors,
        string field,
        string? value,
        string message)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            errors[field] = [message];
        }
    }
}
