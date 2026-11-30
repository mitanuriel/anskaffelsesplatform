using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using VejleProcurement.Application.Cases;
using VejleProcurement.Application.Documents;
using VejleProcurement.Application.Screening;
using VejleProcurement.Application.Tasks;
using VejleProcurement.Domain.Enums;
using VejleProcurement.Web.Components.Pages;

namespace VejleProcurement.IntegrationTests.Cases;

public sealed class CaseLifecyclePageWorkflowTests(ProcurementWebApplicationFactory factory)
    : IClassFixture<ProcurementWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [Fact]
    public async Task Architect_page_information_request_handler_moves_the_case_to_waiting()
    {
        using var client = factory.CreateClient();
        var caseId = await CreateSubmittedCaseAsync(client, "Architect page request");
        (await client.PostAsync($"/api/v1/cases/{caseId}/screening/start", null)).EnsureSuccessStatusCode();
        using var scope = factory.Services.CreateScope();

        var page = new ArchitectScreening();
        Inject(page, nameof(ArchitectScreening.CaseId), caseId);
        Inject(page, "ScreeningWorkflowService", scope.ServiceProvider.GetRequiredService<ScreeningWorkflowService>());
        Inject(page, "Navigation", new TestNavigationManager());

        await InvokeAsync(page, "RequestInformationAsync");

        Assert.Equal(CaseStatus.WaitingForInformation, (await GetCaseAsync(client, caseId)).Status);
        var casePage = await client.GetStringAsync($"/cases/{caseId}");
        Assert.Contains("Information requested", casePage);
        Assert.Contains("Waiting for information", casePage);
    }

    [Fact]
    public async Task Case_detail_page_handlers_resume_and_close_the_documented_workflows()
    {
        using var client = factory.CreateClient();
        var waitingCaseId = await CreateSubmittedCaseAsync(client, "Case detail resume");
        (await client.PostAsync($"/api/v1/cases/{waitingCaseId}/screening/start", null)).EnsureSuccessStatusCode();
        (await client.PostAsync($"/api/v1/cases/{waitingCaseId}/screening/request-information", null)).EnsureSuccessStatusCode();

        using var scope = factory.Services.CreateScope();
        var waitingPage = CreateCaseDetailPage(scope.ServiceProvider, waitingCaseId);

        await InvokeAsync(waitingPage, "MarkInformationSuppliedAsync");

        Assert.Equal(CaseStatus.Screening, (await GetCaseAsync(client, waitingCaseId)).Status);
        Assert.Contains("Information received", await client.GetStringAsync($"/cases/{waitingCaseId}"));

        var readyCaseId = await CreateReadyToCloseCaseAsync(client, "Case detail close");
        var readyPage = CreateCaseDetailPage(scope.ServiceProvider, readyCaseId);

        await InvokeAsync(readyPage, "CloseCaseAsync");

        Assert.Equal(CaseStatus.Closed, (await GetCaseAsync(client, readyCaseId)).Status);
        var closedPage = await client.GetStringAsync($"/cases/{readyCaseId}");
        Assert.Contains("Screening completed", closedPage);
        Assert.Contains("All required tasks completed", closedPage);
        Assert.Contains("Case closed", closedPage);
    }

    [Fact]
    public async Task Specialist_page_information_request_handler_pauses_its_open_task()
    {
        using var client = factory.CreateClient();
        var caseId = await CreateRoutedCaseAsync(client, "Specialist page request");
        var caseDetail = await GetCaseAsync(client, caseId);
        var gdprTask = Assert.Single(caseDetail.Tasks, task => task.Role == GovernanceRole.Gdpr);
        using var scope = factory.Services.CreateScope();

        var page = new SpecialistQueue();
        Inject(page, "TaskWorkflowService", scope.ServiceProvider.GetRequiredService<TaskWorkflowService>());

        await InvokeAsync(page, "RequestInformationAsync", gdprTask.Id);

        var waitingCase = await GetCaseAsync(client, caseId);
        Assert.Equal(CaseStatus.WaitingForInformation, waitingCase.Status);
        Assert.Equal(0, waitingCase.OpenTaskCount);
        var casePage = await client.GetStringAsync($"/cases/{caseId}");
        Assert.Contains("GDPR</strong>", casePage);
        Assert.Contains(" · Waiting for information", System.Net.WebUtility.HtmlDecode(casePage));
    }

    [Fact]
    public async Task Page_handlers_preserve_case_state_when_the_service_rejects_the_request()
    {
        using var client = factory.CreateClient();
        var caseId = await CreateSubmittedCaseAsync(client, "Page handler validation");
        using var scope = factory.Services.CreateScope();

        var architectPage = new ArchitectScreening();
        Inject(architectPage, nameof(ArchitectScreening.CaseId), caseId);
        Inject(architectPage, "ScreeningWorkflowService", scope.ServiceProvider.GetRequiredService<ScreeningWorkflowService>());
        Inject(architectPage, "Navigation", new TestNavigationManager());
        await InvokeAsync(architectPage, "RequestInformationAsync");

        var caseDetailPage = CreateCaseDetailPage(scope.ServiceProvider, caseId);
        await InvokeAsync(caseDetailPage, "MarkInformationSuppliedAsync");
        await InvokeAsync(caseDetailPage, "CloseCaseAsync");

        var specialistPage = new SpecialistQueue();
        Inject(specialistPage, "TaskWorkflowService", scope.ServiceProvider.GetRequiredService<TaskWorkflowService>());
        await InvokeAsync(specialistPage, "RequestInformationAsync", Guid.NewGuid());

        Assert.Equal(CaseStatus.Submitted, (await GetCaseAsync(client, caseId)).Status);
    }

    private static CaseDetail CreateCaseDetailPage(IServiceProvider services, Guid caseId)
    {
        var page = new CaseDetail();
        Inject(page, nameof(CaseDetail.CaseId), caseId);
        Inject(page, "CaseQueryService", services.GetRequiredService<CaseQueryService>());
        Inject(page, "CaseWorkflowService", services.GetRequiredService<CaseWorkflowService>());
        Inject(page, "DocumentReferenceService", services.GetRequiredService<DocumentReferenceService>());
        Inject(page, "ScreeningWorkflowService", services.GetRequiredService<ScreeningWorkflowService>());
        return page;
    }

    private static void Inject(object component, string propertyName, object value)
    {
        var property = component.GetType().GetProperty(
            propertyName,
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.NotNull(property);
        property!.SetValue(component, value);
    }

    private static async Task InvokeAsync(object component, string methodName, params object[] arguments)
    {
        var method = component.GetType().GetMethod(
            methodName,
            BindingFlags.Instance | BindingFlags.NonPublic);
        Assert.NotNull(method);
        var task = Assert.IsAssignableFrom<Task>(method!.Invoke(component, arguments));
        await task;
    }

    private static async Task<Guid> CreateSubmittedCaseAsync(HttpClient client, string systemName)
    {
        var response = await client.PostAsJsonAsync("/api/v1/cases", new
        {
            applicantInitials = "EK",
            systemName,
            purpose = "Verify the component-level workflow handlers against the real services."
        });
        response.EnsureSuccessStatusCode();

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return document.RootElement.GetProperty("id").GetGuid();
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

    private sealed class TestNavigationManager : NavigationManager
    {
        public TestNavigationManager()
        {
            Initialize("http://localhost/", "http://localhost/");
        }

        protected override void NavigateToCore(string uri, bool forceLoad)
        {
        }
    }
}
