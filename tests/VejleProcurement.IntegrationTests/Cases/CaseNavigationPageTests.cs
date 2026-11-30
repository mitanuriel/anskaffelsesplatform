using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace VejleProcurement.IntegrationTests.Cases;

public sealed partial class CaseNavigationPageTests(ProcurementWebApplicationFactory factory)
    : IClassFixture<ProcurementWebApplicationFactory>
{
    [GeneratedRegex("""<a class="task-card" href="([^"]+)">(.*?)</a>""", RegexOptions.Singleline)]
    private static partial Regex TaskCardPattern();

    [Theory]
    [InlineData("/cases/new", "Start an acquisition", "Start a new IT acquisition", "New case")]
    [InlineData("/cases", "Find a case", "Case overview", "Cases")]
    [InlineData("/tasks", "Work on governance tasks", "Specialist task queue", "Tasks")]
    public async Task Landing_card_and_header_link_open_existing_workflow_page(
        string route, string cardHeading, string pageHeading, string navLabel)
    {
        using var client = factory.CreateClient();
        var home = await client.GetStringAsync("/");
        var cards = TaskCardPattern().Matches(home);
        var card = Assert.Single(cards, match => match.Groups[1].Value == route);

        Assert.Equal(3, cards.Count);
        Assert.Contains($"<h2>{cardHeading}</h2>", card.Groups[2].Value);
        Assert.DoesNotContain("<a ", card.Groups[2].Value);
        Assert.DoesNotContain("<button", card.Groups[2].Value);
        Assert.DoesNotContain("id=\"applicant-initials\"", home);
        Assert.Matches($"""href="{Regex.Escape(route)}"[^>]*>{navLabel}</a>""", home);
        Assert.Contains(pageHeading, await client.GetStringAsync(route));
    }

    [Theory]
    [InlineData("http://localhost", true)]
    [InlineData("http://127.0.0.1", true)]
    [InlineData("http://prototype.example", false)]
    public async Task Official_logo_displays_only_for_loopback_in_development(string address, bool expected)
    {
        using var development = factory.WithWebHostBuilder(builder => builder.UseEnvironment("Development"));
        using var client = development.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri(address)
        });
        var home = await client.GetStringAsync("/");

        Assert.Contains("IT Agendas", home);
        Assert.Equal(expected, home.Contains("alt=\"Vejle Kommune logo\"", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Admin_entry_opens_demo_workspace_with_case_navigation()
    {
        using var client = factory.CreateClient();
        Assert.Matches("href=\"/admin\"[^>]*>Admin</a>", await client.GetStringAsync("/"));
        var html = await client.GetStringAsync("/admin");
        Assert.Contains("Demo Administrator workspace", html);
        Assert.Contains("Demo personas are not authentication", html);
        Assert.Contains("View all cases", html);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/cases/new")]
    [InlineData("/admin")]
    [InlineData("/cases")]
    [InlineData("/tasks")]
    [InlineData("/not-found")]
    [InlineData("/Error")]
    public async Task Shared_layout_renders_the_prototype_notice_on_every_tested_route(string route)
    {
        using var client = factory.CreateClient();

        var response = await client.GetAsync(route);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await response.Content.ReadAsStringAsync();
        Assert.DoesNotContain("alt=\"Vejle Kommune logo\"", page, StringComparison.Ordinal);
        Assert.Contains("Prototype boundary:", page, StringComparison.Ordinal);
        Assert.Contains("Synthetic data only.", page, StringComparison.Ordinal);
        Assert.Contains("Demo personas are not authentication.", page, StringComparison.Ordinal);
        Assert.Contains("Seeded rules are course examples, not municipal policy.", page, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Intake_page_explains_the_initials_policy_and_exposes_native_input_guidance()
    {
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/cases/new");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await response.Content.ReadAsStringAsync();
        var decodedPage = WebUtility.HtmlDecode(page);
        Assert.Contains("Use letters only. Spaces, periods, and hyphens are allowed", page, StringComparison.Ordinal);
        Assert.Contains("id=\"applicant-initials\"", page, StringComparison.Ordinal);
        var inputStart = decodedPage.IndexOf("id=\"applicant-initials\"", StringComparison.Ordinal);
        var inputEnd = decodedPage.IndexOf('>', inputStart);
        var input = decodedPage[inputStart..(inputEnd + 1)];
        Assert.Contains("pattern=\"\\p{L}+", input, StringComparison.Ordinal);
        Assert.Contains("required", input, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Architect_screening_labels_its_seeded_configuration_as_a_project_prototype()
    {
        using var client = factory.CreateClient();
        var caseId = await SubmitCaseAsync(client, "Prototype configuration label demo");

        var response = await client.GetAsync($"/cases/{caseId}/screening");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await response.Content.ReadAsStringAsync();
        Assert.Contains("project-owned prototype configuration", page, StringComparison.Ordinal);
        Assert.Contains("seeded questions, routing rules, deadlines, and checklists", page, StringComparison.Ordinal);
        Assert.Contains("not Vejle Kommune policy", page, StringComparison.Ordinal);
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
        Assert.Contains("Case submitted", page, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Case_detail_displays_not_provided_for_every_missing_optional_intake_field()
    {
        using var client = factory.CreateClient();
        var caseId = await SubmitCaseAsync(client, "Optional intake details demo");

        var response = await client.GetAsync($"/cases/{caseId}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var page = await response.Content.ReadAsStringAsync();
        Assert.Contains("Department / location", page, StringComparison.Ordinal);
        Assert.Contains("Desired timeline", page, StringComparison.Ordinal);
        Assert.Equal(5, page.Split("Not provided", StringSplitOptions.None).Length - 1);
    }

    [Fact]
    public async Task Case_detail_displays_not_provided_for_blank_optional_intake_fields()
    {
        using var client = factory.CreateClient();
        var response = await client.PostAsJsonAsync("/api/v1/cases", new
        {
            applicantInitials = "EK",
            systemName = "Blank optional intake details demo",
            purpose = "Verify transparent optional-field display.",
            departmentLocation = "",
            supplier = " ",
            dataCategories = "",
            timeline = "   "
        });
        response.EnsureSuccessStatusCode();

        using var responseDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var caseId = responseDocument.RootElement.GetProperty("id").GetGuid();

        var detailResponse = await client.GetAsync($"/cases/{caseId}");

        Assert.Equal(HttpStatusCode.OK, detailResponse.StatusCode);
        var page = await detailResponse.Content.ReadAsStringAsync();
        Assert.Equal(5, page.Split("Not provided", StringSplitOptions.None).Length - 1);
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
