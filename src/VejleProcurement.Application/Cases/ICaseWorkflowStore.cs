using VejleProcurement.Domain.Entities;

namespace VejleProcurement.Application.Cases;

public interface ICaseWorkflowStore
{
    Task<ProcurementCase?> GetCaseForUpdateAsync(Guid caseId, CancellationToken cancellationToken);
    Task<IReadOnlyList<GovernanceTask>> GetTasksForCaseForUpdateAsync(Guid caseId, CancellationToken cancellationToken);
    Task AddCaseHistoryEventAsync(CaseHistoryEvent historyEvent, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
