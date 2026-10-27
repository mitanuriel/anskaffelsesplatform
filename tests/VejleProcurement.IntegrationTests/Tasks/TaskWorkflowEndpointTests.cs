using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VejleProcurement.Application.Cases;
using VejleProcurement.Application.Tasks;
using VejleProcurement.Domain.Enums;
using VejleProcurement.IntegrationTests.Cases;
using VejleProcurement.Infrastructure.Persistence;

namespace VejleProcurement.IntegrationTests.Tasks;

public sealed class TaskWorkflowEndpointTests(ProcurementWebApplicationFactory factory)
    : IClassFixture<ProcurementWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [Fact]
    public async Task Queue_is_role_scoped_and_completion_requires_the_required_checklist()
    {
        using var client = factory.CreateClient();
        var caseId = await CreateRoutedCaseAsync(client);

        var detailResponse = await client.GetAsync($"/api/v1/cases/{caseId}");
        detailResponse.EnsureSuccessStatusCode();
        var caseDetail = await detailResponse.Content.ReadFromJsonAsync<CaseDetailDto>(JsonOptions);
        Assert.NotNull(caseDetail);
        Assert.Equal(CaseStatus.GovernanceReview, caseDetail.Status);
        Assert.Equal(nameof(GovernanceRole.Gdpr), caseDetail.NextResponsibleRole);
        Assert.Equal(2, caseDetail.OpenTaskCount);
        Assert.Equal(2, caseDetail.Tasks.Count);
        Assert.All(caseDetail.Tasks, task => Assert.Equal(GovernanceTaskStatus.Open, task.Status));
        Assert.All(caseDetail.Tasks, task => Assert.True(task.DueDateUtc > DateTimeOffset.UtcNow));
        Assert.Contains(caseDetail.History, historyEvent => historyEvent.EventType == "ScreeningCompleted");

        var gdprQueue = await GetQueueAsync(client, GovernanceRole.Gdpr);
        var gdprTask = Assert.Single(gdprQueue);
        Assert.Equal(GovernanceRole.Gdpr, gdprTask.Role);
        Assert.Contains("DPIA", Assert.Single(gdprTask.Checklist).Text, StringComparison.Ordinal);

        var procurementQueue = await GetQueueAsync(client, GovernanceRole.Procurement);
        var procurementTask = Assert.Single(procurementQueue);
        Assert.Equal(GovernanceRole.Procurement, procurementTask.Role);

        var blockedCompletion = await client.PostAsync($"/api/v1/tasks/{gdprTask.Id}/complete", null);
        Assert.Equal(HttpStatusCode.BadRequest, blockedCompletion.StatusCode);

        using (var scope = factory.Services.CreateScope())
        {
            var taskWorkflowService = scope.ServiceProvider.GetRequiredService<TaskWorkflowService>();
            var checklistResult = await taskWorkflowService.MarkChecklistItemCompleteAsync(
                gdprTask.Id,
                Assert.Single(gdprTask.Checklist).Id,
                CancellationToken.None);

            Assert.True(checklistResult.IsSuccess);
        }

        var gdprCompletion = await client.PostAsync($"/api/v1/tasks/{gdprTask.Id}/complete", null);
        Assert.Equal(HttpStatusCode.OK, gdprCompletion.StatusCode);
        Assert.Empty(await GetQueueAsync(client, GovernanceRole.Gdpr));

        using (var scope = factory.Services.CreateScope())
        {
            var taskWorkflowService = scope.ServiceProvider.GetRequiredService<TaskWorkflowService>();
            var checklistResult = await taskWorkflowService.MarkChecklistItemCompleteAsync(
                procurementTask.Id,
                Assert.Single(procurementTask.Checklist).Id,
                CancellationToken.None);

            Assert.True(checklistResult.IsSuccess);
        }

        var procurementCompletion = await client.PostAsync($"/api/v1/tasks/{procurementTask.Id}/complete", null);
        Assert.Equal(HttpStatusCode.OK, procurementCompletion.StatusCode);
        Assert.Empty(await GetQueueAsync(client, GovernanceRole.Procurement));

        using var finalScope = factory.Services.CreateScope();
        var dbContext = finalScope.ServiceProvider.GetRequiredService<ProcurementDbContext>();
        var routedCase = await dbContext.Cases
            .Include(caseItem => caseItem.History)
            .SingleAsync(caseItem => caseItem.Id == caseId);

        Assert.Equal(CaseStatus.ReadyToClose, routedCase.Status);
        Assert.Single(routedCase.History, historyEvent => historyEvent.EventType == "AllRequiredTasksCompleted");
    }

    private static async Task<IReadOnlyList<GovernanceTaskDto>> GetQueueAsync(HttpClient client, GovernanceRole role)
    {
        var response = await client.GetAsync($"/api/v1/tasks?role={role}");
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<GovernanceTaskDto[]>(JsonOptions) ?? [];
    }

    private static async Task<Guid> CreateRoutedCaseAsync(HttpClient client)
    {
        var caseResponse = await client.PostAsJsonAsync("/api/v1/cases", new
        {
            applicantInitials = "EK",
            systemName = "Task workflow demo",
            purpose = "Verify role queues and required checklist completion."
        });
        caseResponse.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await caseResponse.Content.ReadAsStringAsync());
        var caseId = document.RootElement.GetProperty("id").GetGuid();

        (await client.PostAsync($"/api/v1/cases/{caseId}/screening/start", null)).EnsureSuccessStatusCode();
        (await client.PutAsJsonAsync($"/api/v1/cases/{caseId}/screening/answers", new
        {
            answers = new[]
            {
                new { questionKey = "processes-personal-data", value = "Yes", comment = (string?)null },
                new { questionKey = "processes-sensitive-data", value = "No", comment = (string?)null },
                new { questionKey = "uses-external-supplier", value = "Yes", comment = (string?)null },
                new { questionKey = "exceeds-demo-budget-threshold", value = "No", comment = (string?)null }
            }
        })).EnsureSuccessStatusCode();
        (await client.PostAsync($"/api/v1/cases/{caseId}/screening/complete", null)).EnsureSuccessStatusCode();

        return caseId;
    }
}
