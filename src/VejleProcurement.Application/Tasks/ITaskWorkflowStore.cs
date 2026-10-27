using VejleProcurement.Domain.Entities;
using VejleProcurement.Domain.Enums;

namespace VejleProcurement.Application.Tasks;

public interface ITaskWorkflowStore
{
    Task<IReadOnlyList<GovernanceTask>> GetOpenTasksForRoleAsync(
        GovernanceRole role,
        CancellationToken cancellationToken);

    Task<IReadOnlyList<GovernanceTask>> GetTasksForCaseAsync(
        Guid caseId,
        CancellationToken cancellationToken);

    Task<GovernanceTask?> GetTaskForUpdateAsync(Guid taskId, CancellationToken cancellationToken);
    Task<ProcurementCase?> GetCaseForUpdateAsync(Guid caseId, CancellationToken cancellationToken);
    Task AddCaseHistoryEventAsync(CaseHistoryEvent historyEvent, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
