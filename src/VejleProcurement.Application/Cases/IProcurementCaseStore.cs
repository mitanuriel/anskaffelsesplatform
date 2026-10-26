using VejleProcurement.Domain.Entities;

namespace VejleProcurement.Application.Cases;

public interface IProcurementCaseStore
{
    Task AddAsync(ProcurementCase procurementCase, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
