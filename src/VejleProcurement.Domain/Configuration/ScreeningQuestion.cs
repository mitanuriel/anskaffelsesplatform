namespace VejleProcurement.Domain.Configuration;

public sealed record ScreeningQuestion(
    string Key,
    string Text,
    int SortOrder,
    bool IsActive);
