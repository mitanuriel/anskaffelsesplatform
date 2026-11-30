using VejleProcurement.Domain.Entities;
using VejleProcurement.Domain.Enums;

namespace VejleProcurement.DomainTests.Entities;

public class ProcurementCaseTests
{
    [Fact]
    public void CompleteScreening_with_tasks_moves_case_to_governance_review_and_writes_history()
    {
        var createdAt = DateTimeOffset.Parse("2026-10-26T09:00:00Z");
        var procurementCase = new ProcurementCase(Guid.NewGuid(), "VK-2026-0001", "EK", "Demo system", "Improve case processing", createdAt);
        procurementCase.Submit(createdAt.AddMinutes(1));
        procurementCase.StartScreening(createdAt.AddMinutes(2));

        procurementCase.CompleteScreening(hasOpenGovernanceTasks: true, createdAt.AddMinutes(3));

        Assert.Equal(CaseStatus.GovernanceReview, procurementCase.Status);
        Assert.Equal("ScreeningCompleted", procurementCase.History[^1].EventType);
        Assert.Equal(CaseStatus.GovernanceReview, procurementCase.History[^1].NewStatus);
    }

    [Fact]
    public void CompleteScreening_without_tasks_requires_manual_coordination()
    {
        var createdAt = DateTimeOffset.Parse("2026-10-26T09:00:00Z");
        var procurementCase = new ProcurementCase(Guid.NewGuid(), "VK-2026-0001", "EK", "Demo system", "Improve case processing", createdAt);
        procurementCase.Submit(createdAt.AddMinutes(1));
        procurementCase.StartScreening(createdAt.AddMinutes(2));

        procurementCase.CompleteScreening(hasOpenGovernanceTasks: false, createdAt.AddMinutes(3));

        Assert.Equal(CaseStatus.ManualCoordinationRequired, procurementCase.Status);
        Assert.Equal("ScreeningCompleted", procurementCase.History[^1].EventType);
        Assert.Equal(CaseStatus.ManualCoordinationRequired, procurementCase.History[^1].NewStatus);
    }

    [Fact]
    public void Close_rejects_a_case_that_is_not_ready_to_close()
    {
        var procurementCase = new ProcurementCase(Guid.NewGuid(), "VK-2026-0001", "EK", "Demo system", "Improve case processing", DateTimeOffset.UtcNow);

        Assert.Throws<InvalidOperationException>(() => procurementCase.Close(DateTimeOffset.UtcNow));
    }

    [Fact]
    public void Information_requested_during_screening_returns_to_screening_when_supplied()
    {
        var createdAt = DateTimeOffset.Parse("2026-10-26T09:00:00Z");
        var procurementCase = new ProcurementCase(Guid.NewGuid(), "VK-2026-0001", "EK", "Demo system", "Improve case processing", createdAt);
        procurementCase.Submit(createdAt.AddMinutes(1));
        procurementCase.StartScreening(createdAt.AddMinutes(2));

        procurementCase.MarkWaitingForInformation("Architect", createdAt.AddMinutes(3));
        procurementCase.ResumeScreening(createdAt.AddMinutes(4));

        Assert.Equal(CaseStatus.Screening, procurementCase.Status);
        Assert.Equal("InformationReceived", procurementCase.History[^1].EventType);
    }
}
