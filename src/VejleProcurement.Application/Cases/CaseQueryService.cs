using VejleProcurement.Application.Tasks;
using VejleProcurement.Domain.Entities;
using VejleProcurement.Domain.Enums;

namespace VejleProcurement.Application.Cases;

public sealed class CaseQueryService(IProcurementCaseStore caseStore)
{
    public async Task<IReadOnlyList<CaseOverviewItemDto>> GetOverviewAsync(CancellationToken cancellationToken)
        => (await caseStore.GetAllAsync(cancellationToken))
            .OrderByDescending(procurementCase => procurementCase.CreatedAtUtc)
            .Select(procurementCase => new CaseOverviewItemDto(
                procurementCase.Id,
                procurementCase.CaseNumber,
                procurementCase.Status,
                procurementCase.SystemName,
                procurementCase.CreatedAtUtc))
            .ToArray();

    public async Task<IReadOnlyList<CaseSummaryDto>> GetSummariesAsync(CancellationToken cancellationToken)
    {
        var procurementCases = await caseStore.GetAllAsync(cancellationToken);
        var summaries = new List<CaseSummaryDto>();

        foreach (var procurementCase in procurementCases.OrderByDescending(item => item.CreatedAtUtc))
        {
            var tasks = await caseStore.GetTasksForCaseAsync(procurementCase.Id, cancellationToken);
            var openTasks = tasks
                .Where(task => task.Status == GovernanceTaskStatus.Open)
                .OrderBy(task => task.DueDateUtc)
                .ThenBy(task => task.Role)
                .ToArray();

            summaries.Add(new CaseSummaryDto(
                procurementCase.Id,
                procurementCase.CaseNumber,
                procurementCase.Status,
                procurementCase.SystemName,
                GetNextResponsibleRole(procurementCase.Status, openTasks),
                openTasks.Length));
        }

        return summaries;
    }

    public async Task<CaseDetailDto?> GetByIdAsync(Guid caseId, CancellationToken cancellationToken)
    {
        var procurementCase = await caseStore.GetByIdAsync(caseId, cancellationToken);
        if (procurementCase is null)
        {
            return null;
        }

        var tasks = await caseStore.GetTasksForCaseAsync(caseId, cancellationToken);
        var openTasks = tasks
            .Where(task => task.Status == GovernanceTaskStatus.Open)
            .OrderBy(task => task.DueDateUtc)
            .ThenBy(task => task.Role)
            .ToArray();

        return new CaseDetailDto(
            procurementCase.Id,
            procurementCase.CaseNumber,
            procurementCase.Status,
            procurementCase.SystemName,
            procurementCase.ApplicantInitials,
            procurementCase.Purpose,
            procurementCase.DepartmentLocation,
            procurementCase.Supplier,
            procurementCase.DataCategories,
            procurementCase.Budget,
            procurementCase.Timeline,
            GetNextResponsibleRole(procurementCase.Status, openTasks),
            openTasks.Length,
            tasks
                .OrderBy(task => task.DueDateUtc)
                .ThenBy(task => task.Role)
                .Select(ToDto)
                .ToArray(),
            procurementCase.History
                .OrderBy(historyEvent => historyEvent.OccurredAtUtc)
                .Select(historyEvent => new CaseHistoryEventDto(
                    historyEvent.OccurredAtUtc,
                    historyEvent.EventType,
                    historyEvent.PreviousStatus,
                    historyEvent.NewStatus,
                    historyEvent.ActorRole))
                .ToArray());
    }

    private static string? GetNextResponsibleRole(
        CaseStatus status,
        IReadOnlyList<GovernanceTask> openTasks)
    {
        if (status == CaseStatus.WaitingForInformation)
        {
            return "Applicant";
        }

        if (status == CaseStatus.ManualCoordinationRequired)
        {
            return "Admin";
        }

        if (openTasks.Count > 0)
        {
            return openTasks[0].Role.ToString();
        }

        return status is CaseStatus.Submitted or CaseStatus.Screening
            ? GovernanceRole.Architect.ToString()
            : null;
    }

    private static GovernanceTaskDto ToDto(GovernanceTask task)
        => new(
            task.Id,
            task.Role,
            task.Title,
            task.Status,
            task.DueDateUtc,
            task.Checklist
                .Select(item => new ChecklistItemDto(item.Id, item.Text, item.IsRequired, item.IsComplete))
                .ToArray());
}

public sealed record CaseOverviewItemDto(
    Guid Id,
    string CaseNumber,
    CaseStatus Status,
    string SystemName,
    DateTimeOffset CreatedAtUtc);
