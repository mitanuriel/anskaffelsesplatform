using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using VejleProcurement.Application.Screening;

namespace VejleProcurement.IntegrationTests.Cases;

public sealed class ScreeningWorkflowEndpointTests(ProcurementWebApplicationFactory factory)
    : IClassFixture<ProcurementWebApplicationFactory>
{
    [Fact]
    public async Task Start_save_and_complete_persists_the_screening_answers()
    {
        using var client = factory.CreateClient();
        var caseId = await CreateSubmittedCaseAsync(client);

        var startResponse = await client.PostAsync($"/api/v1/cases/{caseId}/screening/start", null);
        Assert.Equal(HttpStatusCode.OK, startResponse.StatusCode);

        var saveResponse = await client.PutAsJsonAsync($"/api/v1/cases/{caseId}/screening/answers", new
        {
            answers = new[]
            {
                new { questionKey = "processes-personal-data", value = "Yes", comment = (string?)"Customer contact data" },
                new { questionKey = "processes-sensitive-data", value = "No", comment = (string?)null },
                new { questionKey = "uses-external-supplier", value = "Yes", comment = (string?)null },
                new { questionKey = "exceeds-demo-budget-threshold", value = "No", comment = (string?)null }
            }
        });
        Assert.Equal(HttpStatusCode.OK, saveResponse.StatusCode);

        var screening = await client.GetFromJsonAsync<ScreeningSessionDto>($"/api/v1/cases/{caseId}/screening");
        Assert.NotNull(screening);
        Assert.Equal(4, screening.Questions.Count);
        Assert.Equal(4, screening.Answers.Count);
        Assert.Equal("Customer contact data", screening.Answers.Single(answer =>
            answer.QuestionKey == "processes-personal-data").Comment);

        var completeResponse = await client.PostAsync($"/api/v1/cases/{caseId}/screening/complete", null);
        Assert.Equal(HttpStatusCode.OK, completeResponse.StatusCode);

        var completedScreening = await completeResponse.Content.ReadFromJsonAsync<ScreeningSessionDto>();
        Assert.NotNull(completedScreening);
        Assert.NotNull(completedScreening.CompletedAtUtc);
    }

    private static async Task<Guid> CreateSubmittedCaseAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/api/v1/cases", new
        {
            applicantInitials = "EK",
            systemName = "Demo acquisition platform",
            purpose = "Coordinate governance tasks for a proposed SaaS acquisition."
        });
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return document.RootElement.GetProperty("id").GetGuid();
    }
}
