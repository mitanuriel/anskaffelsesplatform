using VejleProcurement.Domain.Entities;

namespace VejleProcurement.Application.Cases;

public interface IProcurementCaseStore
{
    Task AddAsync(ProcurementCase procurementCase, CancellationToken cancellationToken);
    Task<IReadOnlyList<ProcurementCase>> GetAllAsync(CancellationToken cancellationToken);
    Task<ProcurementCase?> GetByIdAsync(Guid caseId, CancellationToken cancellationToken);
    Task<IReadOnlyList<GovernanceTask>> GetTasksForCaseAsync(Guid caseId, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
