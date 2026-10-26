using VejleProcurement.Domain.Enums;
using VejleProcurement.Domain.Rules;

namespace VejleProcurement.DomainTests.Rules;

public class ScreeningTaskPlannerTests
{
    private static readonly RoutingRule[] Rules =
    [
        new("personal-data", "processes-personal-data", "Yes", GovernanceRole.Gdpr, "GDPR review", 10, "Assess whether a DPIA is required."),
        new("external-supplier", "uses-external-supplier", "Yes", GovernanceRole.Procurement, "Procurement review", 10, "Review the supplier and procurement route."),
        new("sensitive-data", "processes-sensitive-data", "Yes", GovernanceRole.ItSecurity, "Security review", 7, "Review security classification and required controls.")
    ];

    [Fact]
    public void Plan_creates_one_task_for_each_matching_rule()
    {
        var answers = new[]
        {
            new ScreeningAnswer("processes-personal-data", "Yes"),
            new ScreeningAnswer("uses-external-supplier", "Yes"),
            new ScreeningAnswer("processes-sensitive-data", "No")
        };

        var planned = ScreeningTaskPlanner.Plan(answers, Rules, new HashSet<string>());

        Assert.Collection(
            planned.OrderBy(item => item.RuleKey),
            item => Assert.Equal(GovernanceRole.Procurement, item.Role),
            item => Assert.Equal(GovernanceRole.Gdpr, item.Role));
    }

    [Fact]
    public void Plan_does_not_recreate_a_task_that_already_exists_for_its_rule()
    {
        var answers = new[] { new ScreeningAnswer("processes-personal-data", "Yes") };
        var existingRuleKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "personal-data" };

        var planned = ScreeningTaskPlanner.Plan(answers, Rules, existingRuleKeys);

        Assert.Empty(planned);
    }
}
