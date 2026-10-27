using Microsoft.EntityFrameworkCore;
using VejleProcurement.Application.Documents;
using VejleProcurement.Domain.Entities;
using VejleProcurement.Infrastructure.Persistence;

namespace VejleProcurement.Infrastructure.Repositories;

public sealed class EfDocumentReferenceStore(ProcurementDbContext dbContext) : IDocumentReferenceStore
{
    public Task<bool> CaseExistsAsync(Guid caseId, CancellationToken cancellationToken)
        => dbContext.Cases.AnyAsync(procurementCase => procurementCase.Id == caseId, cancellationToken);

    public async Task<IReadOnlyList<DocumentReference>> GetForCaseAsync(
        Guid caseId,
        CancellationToken cancellationToken)
        => await dbContext.Set<DocumentReference>()
            .AsNoTracking()
            .Where(documentReference => documentReference.CaseId == caseId)
            .ToListAsync(cancellationToken);

    public async Task AddAsync(DocumentReference documentReference, CancellationToken cancellationToken)
        => await dbContext.AddAsync(documentReference, cancellationToken);

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
        => await dbContext.SaveChangesAsync(cancellationToken);
}
