using VejleProcurement.Domain.Entities;

namespace VejleProcurement.Application.Documents;

public interface IDocumentReferenceStore
{
    Task<bool> CaseExistsAsync(Guid caseId, CancellationToken cancellationToken);
    Task<IReadOnlyList<DocumentReference>> GetForCaseAsync(Guid caseId, CancellationToken cancellationToken);
    Task AddAsync(DocumentReference documentReference, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
