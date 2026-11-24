using Microsoft.EntityFrameworkCore;
using VejleProcurement.Application.Cases;
using VejleProcurement.Domain.Entities;
using VejleProcurement.Infrastructure.Persistence;

namespace VejleProcurement.Infrastructure.Repositories;

public sealed class EfCaseWorkflowStore(ProcurementDbContext dbContext) : ICaseWorkflowStore
{
    public Task<ProcurementCase?> GetCaseForUpdateAsync(Guid caseId, CancellationToken cancellationToken)
        => dbContext.Cases
            .Include(procurementCase => procurementCase.History)
            .SingleOrDefaultAsync(procurementCase => procurementCase.Id == caseId, cancellationToken);

    public async Task<IReadOnlyList<GovernanceTask>> GetTasksForCaseForUpdateAsync(
        Guid caseId,
        CancellationToken cancellationToken)
        => await dbContext.GovernanceTasks
            .Where(task => task.CaseId == caseId)
            .ToListAsync(cancellationToken);

    public async Task AddCaseHistoryEventAsync(CaseHistoryEvent historyEvent, CancellationToken cancellationToken)
        => await dbContext.AddAsync(historyEvent, cancellationToken);

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
        => await dbContext.SaveChangesAsync(cancellationToken);
}
