using VejleProcurement.Domain.Entities;

namespace VejleProcurement.DomainTests.Entities;

public class ScreeningSessionTests
{
    [Fact]
    public void SaveAnswers_updates_an_existing_answer_instead_of_duplicating_it()
    {
        var startedAt = DateTimeOffset.Parse("2026-10-26T09:00:00Z");
        var session = new ScreeningSession(Guid.NewGuid(), Guid.NewGuid(), startedAt);

        session.SaveAnswers(
        [
            new ScreeningAnswerInput("processes-personal-data", "No")
        ],
        startedAt.AddMinutes(1));
        session.SaveAnswers(
        [
            new ScreeningAnswerInput("processes-personal-data", "Yes", "Contact data is included")
        ],
        startedAt.AddMinutes(2));

        var answer = Assert.Single(session.Answers);
        Assert.Equal("Yes", answer.Value);
        Assert.Equal("Contact data is included", answer.Comment);
        Assert.Equal(startedAt.AddMinutes(2), answer.SavedAtUtc);
    }

    [Fact]
    public void Complete_requires_an_answer_for_every_active_question()
    {
        var startedAt = DateTimeOffset.Parse("2026-10-26T09:00:00Z");
        var session = new ScreeningSession(Guid.NewGuid(), Guid.NewGuid(), startedAt);
        session.SaveAnswers(
        [
            new ScreeningAnswerInput("processes-personal-data", "No")
        ],
        startedAt.AddMinutes(1));

        var exception = Assert.Throws<InvalidOperationException>(() => session.Complete(
            ["processes-personal-data", "uses-external-supplier"],
            startedAt.AddMinutes(2)));

        Assert.Contains("uses-external-supplier", exception.Message, StringComparison.Ordinal);
        Assert.Null(session.CompletedAtUtc);
    }
}
