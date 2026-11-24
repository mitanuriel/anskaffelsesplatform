using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace VejleProcurement.IntegrationTests.Cases;

public sealed class CaseNavigationPageTests(ProcurementWebApplicationFactory factory)
    : IClassFixture<ProcurementWebApplicationFactory>
{
    [Theory]
    [InlineData("/")]
    [InlineData("/cases")]
    [InlineData("/tasks")]
    [InlineData("/not-found")]
    public async Task Shared_layout_renders_the_prototype_notice_on_every_tested_route(string route)
    {
        using var client = factory.CreateClient();

        var response = await client.GetAsync(route);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await response.Content.ReadAsStringAsync();
        Assert.Contains("Prototype boundary:", page, StringComparison.Ordinal);
        Assert.Contains("Synthetic data only.", page, StringComparison.Ordinal);
        Assert.Contains("Demo personas are not authentication.", page, StringComparison.Ordinal);
        Assert.Contains("Seeded rules are course examples, not municipal policy.", page, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Case_detail_renders_a_back_to_overview_link()
    {
        using var client = factory.CreateClient();
        var caseId = await SubmitCaseAsync(client, "Navigation detail demo");

        var response = await client.GetAsync($"/cases/{caseId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await response.Content.ReadAsStringAsync();
        Assert.Contains("href=\"/cases\"", page, StringComparison.Ordinal);
        Assert.Contains("Back to overview", page, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Case_overview_displays_a_submitted_case_and_links_to_its_detail()
    {
        using var client = factory.CreateClient();
        const string systemName = "Navigation overview demo";
        var caseId = await SubmitCaseAsync(client, systemName);

        var response = await client.GetAsync("/cases");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await response.Content.ReadAsStringAsync();
        Assert.Contains("Case overview", page, StringComparison.Ordinal);
        Assert.Contains(systemName, page, StringComparison.Ordinal);
        Assert.Contains($"href=\"/cases/{caseId}\"", page, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Specialist_task_queue_renders_a_back_to_case_overview_link()
    {
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/tasks");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await response.Content.ReadAsStringAsync();
        Assert.Contains("href=\"/cases\"", page, StringComparison.Ordinal);
        Assert.Contains("Back to case overview", page, StringComparison.Ordinal);
    }

    private static async Task<Guid> SubmitCaseAsync(HttpClient client, string systemName)
    {
        var response = await client.PostAsJsonAsync("/api/v1/cases", new
        {
            applicantInitials = "EK",
            systemName,
            purpose = "Verify navigation between the case overview and case detail."
        });
        response.EnsureSuccessStatusCode();

        using var responseDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return responseDocument.RootElement.GetProperty("id").GetGuid();
    }
}
