using VejleProcurement.Domain.Configuration;
using VejleProcurement.Domain.Entities;
using VejleProcurement.Domain.Rules;

namespace VejleProcurement.Application.Screening;

public interface IScreeningWorkflowStore
{
    Task<ProcurementCase?> GetCaseForUpdateAsync(Guid caseId, CancellationToken cancellationToken);
    Task<ScreeningSession?> GetSessionForUpdateAsync(Guid caseId, CancellationToken cancellationToken);
    Task<IReadOnlyList<ScreeningQuestion>> GetActiveQuestionsAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<RoutingRule>> GetRoutingRulesAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<GovernanceTask>> GetTasksForCaseAsync(Guid caseId, CancellationToken cancellationToken);
    Task AddCaseHistoryEventAsync(CaseHistoryEvent historyEvent, CancellationToken cancellationToken);
    Task AddScreeningResponseAsync(ScreeningResponse response, CancellationToken cancellationToken);
    Task AddGovernanceTaskAsync(GovernanceTask governanceTask, CancellationToken cancellationToken);
    Task AddSessionAsync(ScreeningSession session, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
