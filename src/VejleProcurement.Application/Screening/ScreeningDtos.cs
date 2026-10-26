namespace VejleProcurement.Application.Screening;

public sealed record ScreeningSessionDto(
    Guid CaseId,
    DateTimeOffset StartedAtUtc,
    DateTimeOffset? CompletedAtUtc,
    IReadOnlyList<ScreeningQuestionDto> Questions,
    IReadOnlyList<ScreeningAnswerDto> Answers);

public sealed record ScreeningQuestionDto(string Key, string Text, int SortOrder, bool IsRequired);

public sealed record ScreeningAnswerDto(string QuestionKey, string Value, string? Comment, DateTimeOffset SavedAtUtc);

public sealed record ScreeningWorkflowResult(
    ScreeningSessionDto? Session,
    IReadOnlyDictionary<string, string[]> Errors)
{
    public bool IsSuccess => Errors.Count == 0;

    public static ScreeningWorkflowResult Success(ScreeningSessionDto session)
        => new(session, new Dictionary<string, string[]>());

    public static ScreeningWorkflowResult ValidationFailed(string field, string error)
        => new(null, new Dictionary<string, string[]> { [field] = [error] });
}
