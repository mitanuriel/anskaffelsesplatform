namespace VejleProcurement.Application.Screening;

public sealed record SaveScreeningAnswersCommand(IReadOnlyList<ScreeningAnswerInputDto> Answers);

public sealed record ScreeningAnswerInputDto(string? QuestionKey, string? Value, string? Comment = null);
