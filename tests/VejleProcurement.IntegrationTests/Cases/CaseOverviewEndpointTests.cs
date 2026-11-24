using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using VejleProcurement.Application.Cases;

namespace VejleProcurement.IntegrationTests.Cases;

public sealed class CaseOverviewEndpointTests(ProcurementWebApplicationFactory factory)
    : IClassFixture<ProcurementWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [Fact]
    public async Task Get_returns_case_summaries_matching_the_documented_contract()
    {
        using var client = factory.CreateClient();
        var submittedCase = await SubmitCaseAsync(client, "API case overview");

        var response = await client.GetAsync("/api/v1/cases");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var summaries = JsonSerializer.Deserialize<CaseSummaryDto[]>(
            await response.Content.ReadAsStringAsync(),
            JsonOptions);
        var summary = Assert.Single(summaries!);
        Assert.Equal(submittedCase.Id, summary.Id);
        Assert.Equal(submittedCase.CaseNumber, summary.CaseNumber);
        Assert.Equal(submittedCase.Status, summary.Status);
        Assert.Equal(submittedCase.SystemName, summary.SystemName);
        Assert.Equal("Architect", summary.NextResponsibleRole);
        Assert.Equal(0, summary.OpenTaskCount);
    }

    private static async Task<CaseSummaryDto> SubmitCaseAsync(HttpClient client, string systemName)
    {
        var response = await client.PostAsJsonAsync("/api/v1/cases", new
        {
            applicantInitials = "EK",
            systemName,
            purpose = "Verify the public case-summary API contract."
        });
        response.EnsureSuccessStatusCode();

        return JsonSerializer.Deserialize<CaseSummaryDto>(
            await response.Content.ReadAsStringAsync(),
            JsonOptions)!;
    }
}
