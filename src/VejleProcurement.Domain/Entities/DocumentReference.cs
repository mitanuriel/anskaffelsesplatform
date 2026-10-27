namespace VejleProcurement.Domain.Entities;

public sealed class DocumentReference
{
    private DocumentReference()
    {
    }

    public DocumentReference(
        Guid id,
        Guid caseId,
        string displayName,
        string documentType,
        string externalReference,
        DateTimeOffset addedAtUtc)
    {
        if (string.IsNullOrWhiteSpace(displayName)) throw new ArgumentException("A document display name is required.", nameof(displayName));
        if (string.IsNullOrWhiteSpace(documentType)) throw new ArgumentException("A document type is required.", nameof(documentType));
        if (string.IsNullOrWhiteSpace(externalReference)) throw new ArgumentException("An external reference is required.", nameof(externalReference));

        Id = id;
        CaseId = caseId;
        DisplayName = displayName.Trim();
        DocumentType = documentType.Trim();
        ExternalReference = externalReference.Trim();
        AddedAtUtc = addedAtUtc;
    }

    public Guid Id { get; private set; }
    public Guid CaseId { get; private set; }
    public string DisplayName { get; private set; } = null!;
    public string DocumentType { get; private set; } = null!;
    public string ExternalReference { get; private set; } = null!;
    public DateTimeOffset AddedAtUtc { get; private set; }
}
