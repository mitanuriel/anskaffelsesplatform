using VejleProcurement.Domain.Enums;
using VejleProcurement.Domain.Rules;

namespace VejleProcurement.Domain.Entities;

public sealed class ProcurementCase
{
    private readonly List<CaseHistoryEvent> _history = [];

    public ProcurementCase(
        Guid id,
        string caseNumber,
        string applicantInitials,
        string systemName,
        string purpose,
        DateTimeOffset createdAtUtc,
        string? departmentLocation = null,
        string? supplier = null,
        string? dataCategories = null,
        decimal? budget = null,
        string? timeline = null)
    {
        if (string.IsNullOrWhiteSpace(caseNumber)) throw new ArgumentException("Case number is required.", nameof(caseNumber));
        if (string.IsNullOrWhiteSpace(applicantInitials)) throw new ArgumentException("Applicant initials are required.", nameof(applicantInitials));
        if (string.IsNullOrWhiteSpace(systemName)) throw new ArgumentException("System name is required.", nameof(systemName));
        if (string.IsNullOrWhiteSpace(purpose)) throw new ArgumentException("Purpose is required.", nameof(purpose));

        Id = id;
        CaseNumber = caseNumber;
        ApplicantInitials = applicantInitials.Trim();
        SystemName = systemName.Trim();
        Purpose = purpose.Trim();
        CreatedAtUtc = createdAtUtc;
        DepartmentLocation = NormalizeOptional(departmentLocation);
        Supplier = NormalizeOptional(supplier);
        DataCategories = NormalizeOptional(dataCategories);
        Budget = budget;
        Timeline = NormalizeOptional(timeline);
        Status = CaseStatus.Draft;
    }

    public Guid Id { get; }
    public string CaseNumber { get; }
    public string ApplicantInitials { get; }
    public string SystemName { get; }
    public string Purpose { get; }
    public DateTimeOffset CreatedAtUtc { get; }
    public string? DepartmentLocation { get; }
    public string? Supplier { get; }
    public string? DataCategories { get; }
    public decimal? Budget { get; }
    public string? Timeline { get; }
    public CaseStatus Status { get; private set; }
    public IReadOnlyList<CaseHistoryEvent> History => _history;

    public void Submit(DateTimeOffset occurredAtUtc)
        => TransitionTo(CaseStatus.Submitted, "CaseSubmitted", "Applicant", occurredAtUtc);

    public void StartScreening(DateTimeOffset occurredAtUtc)
        => TransitionTo(CaseStatus.Screening, "ScreeningStarted", "Architect", occurredAtUtc);

    public void CompleteScreening(bool hasOpenGovernanceTasks, DateTimeOffset occurredAtUtc)
        => TransitionTo(
            hasOpenGovernanceTasks ? CaseStatus.GovernanceReview : CaseStatus.ManualCoordinationRequired,
            "ScreeningCompleted",
            "Architect",
            occurredAtUtc);

    public void MarkWaitingForInformation(string actorRole, DateTimeOffset occurredAtUtc)
        => TransitionTo(CaseStatus.WaitingForInformation, "InformationRequested", actorRole, occurredAtUtc);

    public void ResumeScreening(DateTimeOffset occurredAtUtc)
        => TransitionTo(CaseStatus.Screening, "InformationReceived", "Applicant", occurredAtUtc);

    public void ResumeGovernanceReview(DateTimeOffset occurredAtUtc)
        => TransitionTo(CaseStatus.GovernanceReview, "InformationReceived", "Applicant", occurredAtUtc);

    public void MarkReadyToClose(DateTimeOffset occurredAtUtc)
        => TransitionTo(CaseStatus.ReadyToClose, "AllRequiredTasksCompleted", "System", occurredAtUtc);

    public void Close(DateTimeOffset occurredAtUtc)
        => TransitionTo(CaseStatus.Closed, "CaseClosed", "Administrator", occurredAtUtc);

    private void TransitionTo(CaseStatus nextStatus, string eventType, string actorRole, DateTimeOffset occurredAtUtc)
    {
        WorkflowStateMachine.EnsureTransition(Status, nextStatus);
        var previousStatus = Status;
        Status = nextStatus;
        _history.Add(new CaseHistoryEvent(
            Guid.NewGuid(),
            occurredAtUtc,
            eventType,
            previousStatus,
            nextStatus,
            actorRole));
    }

    private static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
