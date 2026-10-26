namespace VejleProcurement.Domain.Entities;

public sealed class ScreeningSession
{
    private readonly List<ScreeningResponse> _answers = [];

    public ScreeningSession(Guid id, Guid caseId, DateTimeOffset startedAtUtc)
    {
        Id = id;
        CaseId = caseId;
        StartedAtUtc = startedAtUtc;
    }

    public Guid Id { get; }
    public Guid CaseId { get; }
    public DateTimeOffset StartedAtUtc { get; }
    public DateTimeOffset? CompletedAtUtc { get; private set; }
    public IReadOnlyList<ScreeningResponse> Answers => _answers;

    public void SaveAnswers(IEnumerable<ScreeningAnswerInput> answers, DateTimeOffset savedAtUtc)
    {
        if (CompletedAtUtc is not null)
        {
            throw new InvalidOperationException("A completed screening cannot be changed.");
        }

        foreach (var answer in answers
                     .Where(answer => !string.IsNullOrWhiteSpace(answer.QuestionKey))
                     .GroupBy(answer => answer.QuestionKey, StringComparer.OrdinalIgnoreCase)
                     .Select(group => group.Last()))
        {
            var existing = _answers.SingleOrDefault(stored =>
                string.Equals(stored.QuestionKey, answer.QuestionKey, StringComparison.OrdinalIgnoreCase));

            if (existing is null)
            {
                _answers.Add(new ScreeningResponse(
                    Guid.NewGuid(),
                    answer.QuestionKey.Trim(),
                    answer.Value.Trim(),
                    NormalizeOptional(answer.Comment),
                    savedAtUtc));
            }
            else
            {
                existing.Update(answer.Value, NormalizeOptional(answer.Comment), savedAtUtc);
            }
        }
    }

    public void Complete(IEnumerable<string> requiredQuestionKeys, DateTimeOffset completedAtUtc)
    {
        if (CompletedAtUtc is not null)
        {
            return;
        }

        var answeredKeys = _answers
            .Where(answer => !string.IsNullOrWhiteSpace(answer.Value))
            .Select(answer => answer.QuestionKey)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
        var missingQuestion = requiredQuestionKeys.FirstOrDefault(key => !answeredKeys.Contains(key));

        if (missingQuestion is not null)
        {
            throw new InvalidOperationException($"An answer is required for '{missingQuestion}'.");
        }

        CompletedAtUtc = completedAtUtc;
    }

    private static string? NormalizeOptional(string? value)
        => string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

public sealed class ScreeningResponse
{
    public ScreeningResponse(
        Guid id,
        string questionKey,
        string value,
        string? comment,
        DateTimeOffset savedAtUtc)
    {
        Id = id;
        QuestionKey = questionKey;
        Value = value;
        Comment = comment;
        SavedAtUtc = savedAtUtc;
    }

    public Guid Id { get; }
    public string QuestionKey { get; }
    public string Value { get; private set; }
    public string? Comment { get; private set; }
    public DateTimeOffset SavedAtUtc { get; private set; }

    public void Update(string value, string? comment, DateTimeOffset savedAtUtc)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("An answer value is required.", nameof(value));
        }

        Value = value.Trim();
        Comment = comment;
        SavedAtUtc = savedAtUtc;
    }
}

public sealed record ScreeningAnswerInput(string QuestionKey, string Value, string? Comment = null);
