using VejleProcurement.Application.Cases;
using VejleProcurement.Domain.Entities;
using VejleProcurement.Infrastructure.Persistence;

namespace VejleProcurement.Infrastructure.Repositories;

public sealed class EfProcurementCaseStore(ProcurementDbContext dbContext) : IProcurementCaseStore
{
    public async Task AddAsync(ProcurementCase procurementCase, CancellationToken cancellationToken)
        => await dbContext.Cases.AddAsync(procurementCase, cancellationToken);

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
        => await dbContext.SaveChangesAsync(cancellationToken);
}
