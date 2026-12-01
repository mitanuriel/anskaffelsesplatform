using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.DependencyInjection;
using VejleProcurement.Application.Cases;
using VejleProcurement.Application.Tasks;
using VejleProcurement.Domain.Enums;

namespace VejleProcurement.IntegrationTests.Cases;

public sealed class CaseLifecycleEndpointTests(ProcurementWebApplicationFactory factory)
    : IClassFixture<ProcurementWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [Fact]
    public async Task Architect_information_request_returns_case_to_screening_when_information_is_supplied()
    {
        using var client = factory.CreateClient();
        var caseId = await CreateSubmittedCaseAsync(client, "Architect information request");

        (await client.PostAsync($"/api/v1/cases/{caseId}/screening/start", null)).EnsureSuccessStatusCode();

        var requestResponse = await client.PostAsync(
            $"/api/v1/cases/{caseId}/screening/request-information",
            null);
        Assert.Equal(HttpStatusCode.OK, requestResponse.StatusCode);

        var waitingCase = await GetCaseAsync(client, caseId);
        Assert.Equal(CaseStatus.WaitingForInformation, waitingCase.Status);
        Assert.Equal("Applicant", waitingCase.NextResponsibleRole);
        Assert.Contains(waitingCase.History, history =>
            history.EventType == "InformationRequested" && history.ActorRole == nameof(GovernanceRole.Architect));

        var suppliedResponse = await client.PostAsync($"/api/v1/cases/{caseId}/information-supplied", null);
        Assert.Equal(HttpStatusCode.OK, suppliedResponse.StatusCode);

        var resumedCase = await GetCaseAsync(client, caseId);
        Assert.Equal(CaseStatus.Screening, resumedCase.Status);
        Assert.Contains(resumedCase.History, history => history.EventType == "InformationReceived");

        var screeningResponse = await client.GetAsync($"/api/v1/cases/{caseId}/screening");
        Assert.Equal(HttpStatusCode.OK, screeningResponse.StatusCode);
    }

    [Fact]
    public async Task Specialist_information_request_hides_task_until_information_is_supplied()
    {
        using var client = factory.CreateClient();
        var caseId = await CreateRoutedCaseAsync(client, "Specialist information request");
        var gdprTask = Assert.Single(await GetQueueAsync(client, GovernanceRole.Gdpr));

        var requestResponse = await client.PostAsync(
            $"/api/v1/tasks/{gdprTask.Id}/request-information",
            null);
        Assert.Equal(HttpStatusCode.OK, requestResponse.StatusCode);

        var waitingCase = await GetCaseAsync(client, caseId);
        Assert.Equal(CaseStatus.WaitingForInformation, waitingCase.Status);
        Assert.Equal("Applicant", waitingCase.NextResponsibleRole);
        Assert.Equal(0, waitingCase.OpenTaskCount);
        Assert.Empty(await GetQueueAsync(client, GovernanceRole.Gdpr));

        var suppliedResponse = await client.PostAsync($"/api/v1/cases/{caseId}/information-supplied", null);
        Assert.Equal(HttpStatusCode.OK, suppliedResponse.StatusCode);

        var resumedCase = await GetCaseAsync(client, caseId);
        Assert.Equal(CaseStatus.GovernanceReview, resumedCase.Status);
        Assert.Equal(nameof(GovernanceRole.Gdpr), resumedCase.NextResponsibleRole);
        Assert.Single(await GetQueueAsync(client, GovernanceRole.Gdpr));
    }

    [Fact]
    public async Task Ready_to_close_case_can_be_closed_through_the_demo_workflow()
    {
        using var client = factory.CreateClient();
        var caseId = await CreateReadyToCloseCaseAsync(client, "Close case workflow");

        var closeResponse = await client.PostAsync($"/api/v1/cases/{caseId}/close", null);
        Assert.Equal(HttpStatusCode.OK, closeResponse.StatusCode);

        var closedCase = await GetCaseAsync(client, caseId);
        Assert.Equal(CaseStatus.Closed, closedCase.Status);
        Assert.Contains(closedCase.History, history =>
            history.EventType == "CaseClosed" && history.ActorRole == "Administrator");
    }

    [Fact]
    public async Task Close_rejects_a_case_that_is_not_ready_to_close()
    {
        using var client = factory.CreateClient();
        var caseId = await CreateSubmittedCaseAsync(client, "Reject premature closure");

        var response = await client.PostAsync($"/api/v1/cases/{caseId}/close", null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Manual_coordination_case_cannot_be_closed_through_the_demo_workflow()
    {
        using var client = factory.CreateClient();
        var caseId = await CreateManualCoordinationCaseAsync(client, "Manual coordination closure rejection");

        var manualCoordinationCase = await GetCaseAsync(client, caseId);
        Assert.Equal(CaseStatus.ManualCoordinationRequired, manualCoordinationCase.Status);
        var adminPage = await client.GetStringAsync("/admin");
        Assert.Contains($"/cases/{caseId}", adminPage);
        Assert.Contains("Manual coordination required", adminPage);
        Assert.Equal("Admin", manualCoordinationCase.NextResponsibleRole);

        var casePage = await client.GetStringAsync($"/cases/{caseId}");
        Assert.Contains("Status: <strong>Manual coordination required</strong>", casePage);
        Assert.Contains("<strong>Admin</strong> is the next responsible role", casePage);
        Assert.Contains("0 open governance tasks", casePage);
        Assert.Contains("No demo routing rule matched this screening.", casePage);
        Assert.DoesNotContain(">Close case</button>", casePage);

        var response = await client.PostAsync($"/api/v1/cases/{caseId}/close", null);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(CaseStatus.ManualCoordinationRequired, (await GetCaseAsync(client, caseId)).Status);
    }

    private static async Task<Guid> CreateSubmittedCaseAsync(HttpClient client, string systemName)
    {
        var response = await client.PostAsJsonAsync("/api/v1/cases", new
        {
            applicantInitials = "EK",
            systemName,
            purpose = "Verify the documented information-request and closure lifecycle."
        });
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return document.RootElement.GetProperty("id").GetGuid();
    }

    private static async Task<Guid> CreateRoutedCaseAsync(HttpClient client, string systemName)
    {
        var caseId = await CreateSubmittedCaseAsync(client, systemName);
        (await client.PostAsync($"/api/v1/cases/{caseId}/screening/start", null)).EnsureSuccessStatusCode();
        (await client.PutAsJsonAsync($"/api/v1/cases/{caseId}/screening/answers", new
        {
            answers = new[]
            {
                new { questionKey = "processes-personal-data", value = "Yes", comment = (string?)null },
                new { questionKey = "processes-sensitive-data", value = "No", comment = (string?)null },
                new { questionKey = "uses-external-supplier", value = "No", comment = (string?)null },
                new { questionKey = "exceeds-demo-budget-threshold", value = "No", comment = (string?)null }
            }
        })).EnsureSuccessStatusCode();
        (await client.PostAsync($"/api/v1/cases/{caseId}/screening/complete", null)).EnsureSuccessStatusCode();
        return caseId;
    }

    private async Task<Guid> CreateReadyToCloseCaseAsync(HttpClient client, string systemName)
    {
        var caseId = await CreateRoutedCaseAsync(client, systemName);
        var routedCase = await GetCaseAsync(client, caseId);
        using var scope = factory.Services.CreateScope();
        var taskWorkflowService = scope.ServiceProvider.GetRequiredService<TaskWorkflowService>();

        foreach (var task in routedCase.Tasks)
        {
            foreach (var checklistItem in task.Checklist.Where(item => item.IsRequired))
            {
                var checklistResult = await taskWorkflowService.MarkChecklistItemCompleteAsync(
                    task.Id,
                    checklistItem.Id,
                    CancellationToken.None);
                Assert.True(checklistResult.IsSuccess);
            }

            (await client.PostAsync($"/api/v1/tasks/{task.Id}/complete", null)).EnsureSuccessStatusCode();
        }

        Assert.Equal(CaseStatus.ReadyToClose, (await GetCaseAsync(client, caseId)).Status);
        return caseId;
    }

    private static async Task<Guid> CreateManualCoordinationCaseAsync(HttpClient client, string systemName)
    {
        var caseId = await CreateSubmittedCaseAsync(client, systemName);
        (await client.PostAsync($"/api/v1/cases/{caseId}/screening/start", null)).EnsureSuccessStatusCode();
        (await client.PutAsJsonAsync($"/api/v1/cases/{caseId}/screening/answers", new
        {
            answers = NoRouteAnswers()
        })).EnsureSuccessStatusCode();
        (await client.PostAsync($"/api/v1/cases/{caseId}/screening/complete", null)).EnsureSuccessStatusCode();
        return caseId;
    }

    private static object[] NoRouteAnswers() =>
    [
        new { questionKey = "processes-personal-data", value = "No", comment = (string?)null },
        new { questionKey = "processes-sensitive-data", value = "No", comment = (string?)null },
        new { questionKey = "uses-external-supplier", value = "No", comment = (string?)null },
        new { questionKey = "exceeds-demo-budget-threshold", value = "No", comment = (string?)null }
    ];

    private static async Task<CaseDetailDto> GetCaseAsync(HttpClient client, Guid caseId)
    {
        var response = await client.GetAsync($"/api/v1/cases/{caseId}");
        response.EnsureSuccessStatusCode();
        return JsonSerializer.Deserialize<CaseDetailDto>(
            await response.Content.ReadAsStringAsync(),
            JsonOptions)!;
    }

    private static async Task<IReadOnlyList<GovernanceTaskDto>> GetQueueAsync(HttpClient client, GovernanceRole role)
    {
        var response = await client.GetAsync($"/api/v1/tasks?role={role}");
        response.EnsureSuccessStatusCode();
        return JsonSerializer.Deserialize<GovernanceTaskDto[]>(
            await response.Content.ReadAsStringAsync(),
            JsonOptions) ?? [];
    }
}
