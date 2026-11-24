using VejleProcurement.Domain.Entities;
using VejleProcurement.Domain.Enums;

namespace VejleProcurement.DomainTests.Entities;

public class GovernanceTaskTests
{
    [Fact]
    public void Complete_rejects_task_when_a_required_checklist_item_is_open()
    {
        var requiredItem = new ChecklistItem(Guid.NewGuid(), "Assess DPIA requirement", true);
        var task = CreateTask(requiredItem);

        var exception = Assert.Throws<InvalidOperationException>(() => task.Complete(DateTimeOffset.UtcNow));

        Assert.Contains("required checklist", exception.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Equal(GovernanceTaskStatus.Open, task.Status);
    }

    [Fact]
    public void Complete_marks_task_as_completed_when_required_items_are_done()
    {
        var requiredItem = new ChecklistItem(Guid.NewGuid(), "Assess DPIA requirement", true);
        requiredItem.MarkComplete();
        var task = CreateTask(requiredItem);

        task.Complete(DateTimeOffset.UtcNow);

        Assert.Equal(GovernanceTaskStatus.Completed, task.Status);
        Assert.NotNull(task.CompletedAtUtc);
    }

    [Fact]
    public void Request_information_pauses_task_until_information_is_supplied()
    {
        var task = CreateTask(new ChecklistItem(Guid.NewGuid(), "Assess DPIA requirement", true));

        task.RequestInformation();

        Assert.Equal(GovernanceTaskStatus.WaitingForInformation, task.Status);
        Assert.Throws<InvalidOperationException>(() => task.Complete(DateTimeOffset.UtcNow));

        task.ResumeAfterInformation();

        Assert.Equal(GovernanceTaskStatus.Open, task.Status);
    }

    private static GovernanceTask CreateTask(ChecklistItem item) => new(
        Guid.NewGuid(),
        Guid.NewGuid(),
        "personal-data",
        GovernanceRole.Gdpr,
        "GDPR review",
        DateTimeOffset.UtcNow.AddDays(10),
        [item]);
}
