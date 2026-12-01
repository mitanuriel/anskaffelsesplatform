using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VejleProcurement.Application.Cases;
using VejleProcurement.Application.Screening;
using VejleProcurement.Domain.Enums;
using VejleProcurement.Infrastructure.Persistence;

namespace VejleProcurement.IntegrationTests.Cases;

public sealed class ScreeningWorkflowEndpointTests(ProcurementWebApplicationFactory factory)
    : IClassFixture<ProcurementWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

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

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<ProcurementDbContext>();
            var tasks = await dbContext.GovernanceTasks
                .Include(task => task.Checklist)
                .Where(task => task.CaseId == caseId)
                .OrderBy(task => task.RuleKey)
                .ToListAsync();
            var routedCase = await dbContext.Cases
                .Include(caseItem => caseItem.History)
                .SingleAsync(caseItem => caseItem.Id == caseId);

            Assert.Collection(
                tasks,
                task => Assert.Equal(GovernanceRole.Procurement, task.Role),
                task =>
                {
                    Assert.Equal(GovernanceRole.Gdpr, task.Role);
                    var dpiaItem = Assert.Single(task.Checklist);
                    Assert.True(dpiaItem.IsRequired);
                    Assert.Contains("DPIA", dpiaItem.Text, StringComparison.Ordinal);
                });
            Assert.Equal(CaseStatus.GovernanceReview, routedCase.Status);
            Assert.Single(routedCase.History, historyEvent => historyEvent.EventType == "ScreeningCompleted");

            var taskSummaryService = scope.ServiceProvider.GetRequiredService<ScreeningTaskSummaryService>();
            var taskSummaries = await taskSummaryService.GetForCaseAsync(caseId, CancellationToken.None);
            var gdprSummary = Assert.Single(taskSummaries, task => task.Role == nameof(GovernanceRole.Gdpr));
            Assert.Contains("DPIA", Assert.Single(gdprSummary.RequiredChecklistItems), StringComparison.Ordinal);
            Assert.Single(taskSummaries, task => task.Role == nameof(GovernanceRole.Procurement));
        }

        var retryResponse = await client.PostAsync($"/api/v1/cases/{caseId}/screening/complete", null);
        Assert.Equal(HttpStatusCode.OK, retryResponse.StatusCode);

        using (var scope = factory.Services.CreateScope())
        {
            var dbContext = scope.ServiceProvider.GetRequiredService<ProcurementDbContext>();
            var taskCount = await dbContext.GovernanceTasks.CountAsync(task => task.CaseId == caseId);
            var routedCase = await dbContext.Cases
                .Include(caseItem => caseItem.History)
                .SingleAsync(caseItem => caseItem.Id == caseId);

            Assert.Equal(2, taskCount);
            Assert.Single(routedCase.History, historyEvent => historyEvent.EventType == "ScreeningCompleted");
        }
    }

    [Fact]
    public async Task Complete_with_only_the_budget_threshold_matching_creates_a_finance_task()
    {
        using var client = factory.CreateClient();
        var caseId = await CreateSubmittedCaseAsync(client);

        var startResponse = await client.PostAsync($"/api/v1/cases/{caseId}/screening/start", null);
        Assert.Equal(HttpStatusCode.OK, startResponse.StatusCode);

        var saveResponse = await client.PutAsJsonAsync($"/api/v1/cases/{caseId}/screening/answers", new
        {
            answers = new[]
            {
                new { questionKey = "processes-personal-data", value = "No" },
                new { questionKey = "processes-sensitive-data", value = "No" },
                new { questionKey = "uses-external-supplier", value = "No" },
                new { questionKey = "exceeds-demo-budget-threshold", value = "Yes" }
            }
        });
        Assert.Equal(HttpStatusCode.OK, saveResponse.StatusCode);

        var completeResponse = await client.PostAsync($"/api/v1/cases/{caseId}/screening/complete", null);
        Assert.Equal(HttpStatusCode.OK, completeResponse.StatusCode);

        var caseDetail = await GetCaseAsync(client, caseId);
        Assert.Equal(CaseStatus.GovernanceReview, caseDetail.Status);
        Assert.Equal("Finance", caseDetail.NextResponsibleRole);
        Assert.Equal(1, caseDetail.OpenTaskCount);

        var task = Assert.Single(caseDetail.Tasks);
        Assert.Equal(GovernanceRole.Finance, task.Role);
        Assert.Equal("Finance review", task.Title);
        var checklistItem = Assert.Single(task.Checklist);
        Assert.Equal("Confirm funding and budget approval.", checklistItem.Text);
        Assert.True(checklistItem.IsRequired);
    }

    [Fact]
    public async Task Complete_with_no_matching_rules_requires_manual_coordination_without_creating_tasks()
    {
        using var client = factory.CreateClient();
        var caseId = await CreateSubmittedCaseAsync(client);

        var startResponse = await client.PostAsync($"/api/v1/cases/{caseId}/screening/start", null);
        Assert.Equal(HttpStatusCode.OK, startResponse.StatusCode);

        var saveResponse = await client.PutAsJsonAsync($"/api/v1/cases/{caseId}/screening/answers", new
        {
            answers = new[]
            {
                new { questionKey = "processes-personal-data", value = "No", comment = (string?)null },
                new { questionKey = "processes-sensitive-data", value = "No", comment = (string?)null },
                new { questionKey = "uses-external-supplier", value = "No", comment = (string?)null },
                new { questionKey = "exceeds-demo-budget-threshold", value = "No", comment = (string?)null }
            }
        });
        Assert.Equal(HttpStatusCode.OK, saveResponse.StatusCode);

        var completeResponse = await client.PostAsync($"/api/v1/cases/{caseId}/screening/complete", null);
        Assert.Equal(HttpStatusCode.OK, completeResponse.StatusCode);

        var manualCoordinationCase = await GetCaseAsync(client, caseId);
        Assert.Equal(CaseStatus.ManualCoordinationRequired, manualCoordinationCase.Status);
        Assert.Equal("Admin", manualCoordinationCase.NextResponsibleRole);
        Assert.Equal(0, manualCoordinationCase.OpenTaskCount);
        Assert.Empty(manualCoordinationCase.Tasks);
        Assert.Single(manualCoordinationCase.History, historyEvent => historyEvent.EventType == "ScreeningCompleted");

        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ProcurementDbContext>();
        var routedCase = await dbContext.Cases
            .Include(caseItem => caseItem.History)
            .SingleAsync(caseItem => caseItem.Id == caseId);

        Assert.Equal(CaseStatus.ManualCoordinationRequired, routedCase.Status);
        Assert.Empty(await dbContext.GovernanceTasks.Where(task => task.CaseId == caseId).ToListAsync());
        Assert.Single(routedCase.History, historyEvent => historyEvent.EventType == "ScreeningCompleted");

        var retryResponse = await client.PostAsync($"/api/v1/cases/{caseId}/screening/complete", null);
        Assert.Equal(HttpStatusCode.OK, retryResponse.StatusCode);

        var retriedCase = await GetCaseAsync(client, caseId);
        Assert.Equal(CaseStatus.ManualCoordinationRequired, retriedCase.Status);
        Assert.Equal("Admin", retriedCase.NextResponsibleRole);
        Assert.Empty(retriedCase.Tasks);
        Assert.Single(retriedCase.History, historyEvent => historyEvent.EventType == "ScreeningCompleted");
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

    private static async Task<CaseDetailDto> GetCaseAsync(HttpClient client, Guid caseId)
    {
        var response = await client.GetAsync($"/api/v1/cases/{caseId}");
        response.EnsureSuccessStatusCode();
        return JsonSerializer.Deserialize<CaseDetailDto>(
            await response.Content.ReadAsStringAsync(),
            JsonOptions)!;
    }
}
