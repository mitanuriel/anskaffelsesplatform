using Microsoft.EntityFrameworkCore;
using VejleProcurement.Application.Tasks;
using VejleProcurement.Domain.Entities;
using VejleProcurement.Domain.Enums;
using VejleProcurement.Infrastructure.Persistence;

namespace VejleProcurement.Infrastructure.Repositories;

public sealed class EfTaskWorkflowStore(ProcurementDbContext dbContext) : ITaskWorkflowStore
{
    public async Task<IReadOnlyList<GovernanceTask>> GetOpenTasksForRoleAsync(
        GovernanceRole role,
        CancellationToken cancellationToken)
    {
        var tasks = await dbContext.GovernanceTasks
            .AsNoTracking()
            .Include(task => task.Checklist)
            .Where(task => task.Role == role && task.Status != GovernanceTaskStatus.Completed)
            .ToListAsync(cancellationToken);

        return tasks
            .OrderBy(task => task.DueDateUtc)
            .ThenBy(task => task.Title)
            .ToArray();
    }

    public async Task<IReadOnlyList<GovernanceTask>> GetTasksForCaseAsync(
        Guid caseId,
        CancellationToken cancellationToken)
        => await dbContext.GovernanceTasks
            .Where(task => task.CaseId == caseId)
            .ToListAsync(cancellationToken);

    public Task<GovernanceTask?> GetTaskForUpdateAsync(Guid taskId, CancellationToken cancellationToken)
        => dbContext.GovernanceTasks
            .Include(task => task.Checklist)
            .SingleOrDefaultAsync(task => task.Id == taskId, cancellationToken);

    public Task<ProcurementCase?> GetCaseForUpdateAsync(Guid caseId, CancellationToken cancellationToken)
        => dbContext.Cases
            .Include(procurementCase => procurementCase.History)
            .SingleOrDefaultAsync(procurementCase => procurementCase.Id == caseId, cancellationToken);

    public async Task AddCaseHistoryEventAsync(CaseHistoryEvent historyEvent, CancellationToken cancellationToken)
        => await dbContext.AddAsync(historyEvent, cancellationToken);

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
        => await dbContext.SaveChangesAsync(cancellationToken);
}
