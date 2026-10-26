using Microsoft.EntityFrameworkCore;
using VejleProcurement.Application.Screening;
using VejleProcurement.Domain.Configuration;
using VejleProcurement.Domain.Entities;
using VejleProcurement.Domain.Rules;
using VejleProcurement.Infrastructure.Persistence;

namespace VejleProcurement.Infrastructure.Repositories;

public sealed class EfScreeningWorkflowStore(ProcurementDbContext dbContext) : IScreeningWorkflowStore
{
    public Task<ProcurementCase?> GetCaseForUpdateAsync(Guid caseId, CancellationToken cancellationToken)
        => dbContext.Cases
            .Include(procurementCase => procurementCase.History)
            .SingleOrDefaultAsync(procurementCase => procurementCase.Id == caseId, cancellationToken);

    public Task<ScreeningSession?> GetSessionForUpdateAsync(Guid caseId, CancellationToken cancellationToken)
        => dbContext.ScreeningSessions
            .Include(session => session.Answers)
            .SingleOrDefaultAsync(session => session.CaseId == caseId, cancellationToken);

    public async Task<IReadOnlyList<ScreeningQuestion>> GetActiveQuestionsAsync(CancellationToken cancellationToken)
        => await dbContext.ScreeningQuestions
            .AsNoTracking()
            .Where(question => question.IsActive)
            .OrderBy(question => question.SortOrder)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<RoutingRule>> GetRoutingRulesAsync(CancellationToken cancellationToken)
        => await dbContext.RoutingRules
            .AsNoTracking()
            .OrderBy(rule => rule.Key)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<GovernanceTask>> GetTasksForCaseAsync(Guid caseId, CancellationToken cancellationToken)
        => await dbContext.GovernanceTasks
            .Include(task => task.Checklist)
            .Where(task => task.CaseId == caseId)
            .ToListAsync(cancellationToken);

    public async Task AddCaseHistoryEventAsync(CaseHistoryEvent historyEvent, CancellationToken cancellationToken)
        => await dbContext.AddAsync(historyEvent, cancellationToken);

    public async Task AddScreeningResponseAsync(ScreeningResponse response, CancellationToken cancellationToken)
        => await dbContext.AddAsync(response, cancellationToken);

    public async Task AddGovernanceTaskAsync(GovernanceTask governanceTask, CancellationToken cancellationToken)
        => await dbContext.GovernanceTasks.AddAsync(governanceTask, cancellationToken);

    public async Task AddSessionAsync(ScreeningSession session, CancellationToken cancellationToken)
        => await dbContext.ScreeningSessions.AddAsync(session, cancellationToken);

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
        => await dbContext.SaveChangesAsync(cancellationToken);
}
