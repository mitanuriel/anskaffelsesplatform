using VejleProcurement.Domain.Enums;

namespace VejleProcurement.Domain.Rules;

public sealed record ScreeningAnswer(string QuestionKey, string Value, string? Comment = null);

public sealed record RoutingRule(
    string Key,
    string QuestionKey,
    string ExpectedValue,
    GovernanceRole TargetRole,
    string TaskTitle,
    int DueDays,
    string ChecklistItemText);

public sealed record PlannedGovernanceTask(
    string RuleKey,
    GovernanceRole Role,
    string Title,
    int DueDays,
    string ChecklistItemText);

public static class ScreeningTaskPlanner
{
    public static IReadOnlyList<PlannedGovernanceTask> Plan(
        IEnumerable<ScreeningAnswer> answers,
        IEnumerable<RoutingRule> rules,
        ISet<string> existingRuleKeys)
    {
        var answerByQuestion = answers
            .GroupBy(answer => answer.QuestionKey, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.Last().Value, StringComparer.OrdinalIgnoreCase);

        return rules
            .Where(rule => !existingRuleKeys.Contains(rule.Key))
            .Where(rule => answerByQuestion.TryGetValue(rule.QuestionKey, out var answer)
                           && string.Equals(answer, rule.ExpectedValue, StringComparison.OrdinalIgnoreCase))
            .GroupBy(rule => rule.Key, StringComparer.OrdinalIgnoreCase)
            .Select(group => group.First())
            .Select(rule => new PlannedGovernanceTask(
                rule.Key,
                rule.TargetRole,
                rule.TaskTitle,
                rule.DueDays,
                rule.ChecklistItemText))
            .ToList();
    }
}
