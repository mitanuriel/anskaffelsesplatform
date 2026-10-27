using VejleProcurement.Application.Cases;
using VejleProcurement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using VejleProcurement.Infrastructure.Persistence;

namespace VejleProcurement.Infrastructure.Repositories;

public sealed class EfProcurementCaseStore(ProcurementDbContext dbContext) : IProcurementCaseStore
{
    public async Task AddAsync(ProcurementCase procurementCase, CancellationToken cancellationToken)
        => await dbContext.Cases.AddAsync(procurementCase, cancellationToken);

    public async Task<IReadOnlyList<ProcurementCase>> GetAllAsync(CancellationToken cancellationToken)
        => await dbContext.Cases
            .AsNoTracking()
            .ToListAsync(cancellationToken);

    public Task<ProcurementCase?> GetByIdAsync(Guid caseId, CancellationToken cancellationToken)
        => dbContext.Cases
            .AsNoTracking()
            .Include(procurementCase => procurementCase.History)
            .SingleOrDefaultAsync(procurementCase => procurementCase.Id == caseId, cancellationToken);

    public async Task<IReadOnlyList<GovernanceTask>> GetTasksForCaseAsync(
        Guid caseId,
        CancellationToken cancellationToken)
        => await dbContext.GovernanceTasks
            .AsNoTracking()
            .Include(task => task.Checklist)
            .Where(task => task.CaseId == caseId)
            .ToListAsync(cancellationToken);

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
        => await dbContext.SaveChangesAsync(cancellationToken);
}
