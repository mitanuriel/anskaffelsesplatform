using VejleProcurement.Application.Time;
using VejleProcurement.Domain.Entities;

namespace VejleProcurement.Application.Documents;

public sealed class DocumentReferenceService(IDocumentReferenceStore store, IClock clock)
{
    public async Task<IReadOnlyList<DocumentReferenceDto>> GetForCaseAsync(
        Guid caseId,
        CancellationToken cancellationToken)
        => (await store.GetForCaseAsync(caseId, cancellationToken))
            .OrderByDescending(reference => reference.AddedAtUtc)
            .Select(ToDto)
            .ToArray();

    public async Task<DocumentReferenceResult> AddAsync(
        Guid caseId,
        AddDocumentReferenceCommand command,
        CancellationToken cancellationToken)
    {
        if (!await store.CaseExistsAsync(caseId, cancellationToken))
        {
            return DocumentReferenceResult.ValidationFailed("caseId", "The procurement case was not found.");
        }

        var errors = Validate(command);
        if (errors.Count > 0)
        {
            return new DocumentReferenceResult(null, errors);
        }

        var documentReference = new DocumentReference(
            Guid.NewGuid(),
            caseId,
            command.DisplayName!,
            command.DocumentType!,
            command.ExternalReference!,
            clock.UtcNow);
        await store.AddAsync(documentReference, cancellationToken);
        await store.SaveChangesAsync(cancellationToken);

        return DocumentReferenceResult.Success(ToDto(documentReference));
    }

    private static Dictionary<string, string[]> Validate(AddDocumentReferenceCommand command)
    {
        var errors = new Dictionary<string, string[]>();
        AddRequiredError(errors, nameof(command.DisplayName), command.DisplayName, "A display name is required.");
        AddRequiredError(errors, nameof(command.DocumentType), command.DocumentType, "A document type is required.");
        AddRequiredError(errors, nameof(command.ExternalReference), command.ExternalReference, "A URL or external identifier is required.");

        if (command.DisplayName?.Length > 200)
        {
            errors[nameof(command.DisplayName)] = ["Display name must be 200 characters or fewer."];
        }

        if (command.DocumentType?.Length > 100)
        {
            errors[nameof(command.DocumentType)] = ["Document type must be 100 characters or fewer."];
        }

        if (command.ExternalReference?.Length > 1000)
        {
            errors[nameof(command.ExternalReference)] = ["URL or external identifier must be 1000 characters or fewer."];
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

    private static DocumentReferenceDto ToDto(DocumentReference documentReference)
        => new(
            documentReference.Id,
            documentReference.DisplayName,
            documentReference.DocumentType,
            documentReference.ExternalReference,
            documentReference.AddedAtUtc);
}

public sealed record AddDocumentReferenceCommand(
    string? DisplayName,
    string? DocumentType,
    string? ExternalReference);

public sealed record DocumentReferenceDto(
    Guid Id,
    string DisplayName,
    string DocumentType,
    string ExternalReference,
    DateTimeOffset AddedAtUtc);

public sealed record DocumentReferenceResult(
    DocumentReferenceDto? Reference,
    IReadOnlyDictionary<string, string[]> Errors)
{
    public bool IsSuccess => Errors.Count == 0;

    public static DocumentReferenceResult Success(DocumentReferenceDto documentReference)
        => new(documentReference, new Dictionary<string, string[]>());

    public static DocumentReferenceResult ValidationFailed(string field, string error)
        => new(null, new Dictionary<string, string[]> { [field] = [error] });
}
