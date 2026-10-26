namespace VejleProcurement.Application.Cases;

public sealed class CaseQueryService(IProcurementCaseStore caseStore)
{
    public async Task<CaseDetailDto?> GetByIdAsync(Guid caseId, CancellationToken cancellationToken)
    {
        var procurementCase = await caseStore.GetByIdAsync(caseId, cancellationToken);
        if (procurementCase is null)
        {
            return null;
        }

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
            "Architect",
            0,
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
}
