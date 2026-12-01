using System.Collections;
using System.Net.Http.Json;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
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
    public async Task New_case_form_renders_validation_then_navigates_to_the_saved_case()
    {
        using var client = factory.CreateClient();
        using var scope = factory.Services.CreateScope();
        var navigation = new TestNavigationManager();
        var activator = new FormComponentActivator();
        using var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton<IComponentActivator>(activator)
            .AddSingleton<NavigationManager>(navigation)
            .AddSingleton(scope.ServiceProvider.GetRequiredService<CaseSubmissionService>())
            .BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var page = await renderer.RenderComponentAsync<NewCase>();
            var form = Assert.IsType<EditForm>(activator.Form);
            var model = form.Model;
            Assert.NotNull(model);
            var editContext = new EditContext(model);

            Inject(model, "ApplicantInitials", "A1");
            Inject(model, "Budget", -1m);
            await form.OnSubmit.InvokeAsync(editContext);

            var errors = page.ToHtmlString();
            Assert.Contains("Applicant initials may contain letters", errors);
            Assert.Contains("System name is required.", errors);
            Assert.Contains("Purpose is required.", errors);
            Assert.Contains("Budget cannot be negative.", errors);
            Assert.Null(navigation.Destination);

            Inject(model, "ApplicantInitials", "Æ.B.");
            Inject(model, "SystemName", "Intake component workflow");
            Inject(model, "Purpose", "Verify submission from the relocated intake component.");
            Inject(model, "Budget", 200m);
            await form.OnSubmit.InvokeAsync(editContext);

            var destination = Assert.IsType<string>(navigation.Destination);
            Assert.StartsWith("/cases/", destination);
            var saved = await GetCaseAsync(client, Guid.Parse(destination["/cases/".Length..]));
            Assert.Equal(CaseStatus.Submitted, saved.Status);
            Assert.Equal("Æ.B.", saved.ApplicantInitials);
            Assert.Equal(200m, saved.Budget);
            var submittedPage = await client.GetStringAsync(destination);
            Assert.Contains("Status: <strong>Submitted</strong>", submittedPage);
            Assert.Contains("<strong>Architect</strong> is the next responsible role", submittedPage);
            Assert.Contains("0 open governance tasks", submittedPage);
            Assert.Contains("Case submitted", submittedPage);
        });
    }

    [Fact]
    public async Task Architect_page_saves_partial_answers_and_keeps_screening_open()
    {
        using var client = factory.CreateClient();
        var caseId = await CreateSubmittedCaseAsync(client, "Partial screening");
        using var scope = factory.Services.CreateScope();
        var activator = new FormComponentActivator();
        using var services = new ServiceCollection()
            .AddLogging()
            .AddSingleton<IComponentActivator>(activator)
            .AddSingleton<NavigationManager>(new TestNavigationManager())
            .AddSingleton(scope.ServiceProvider.GetRequiredService<CaseQueryService>())
            .AddSingleton(scope.ServiceProvider.GetRequiredService<ScreeningWorkflowService>())
            .AddSingleton(scope.ServiceProvider.GetRequiredService<ScreeningTaskSummaryService>())
            .BuildServiceProvider();
        await using var renderer = new HtmlRenderer(services, services.GetRequiredService<ILoggerFactory>());

        await renderer.Dispatcher.InvokeAsync(async () =>
        {
            var page = await renderer.RenderComponentAsync<ArchitectScreening>(
                ParameterView.FromDictionary(new Dictionary<string, object?> { [nameof(ArchitectScreening.CaseId)] = caseId }));
            var form = Assert.IsType<EditForm>(activator.Form);
            var answers = Assert.IsAssignableFrom<IDictionary>(form.Model);
            var editContext = new EditContext(answers);

            await form.OnSubmit.InvokeAsync(editContext);
            Assert.Matches("(?s)Save answers.*role=\"alert\">Select Yes or No for at least one question", page.ToHtmlString());

            var selectedAnswer = answers["processes-personal-data"];
            var unansweredQuestion = answers["exceeds-demo-budget-threshold"];
            Assert.NotNull(selectedAnswer);
            Assert.NotNull(unansweredQuestion);
            Inject(selectedAnswer, "Value", "Yes");
            Inject(selectedAnswer, "Comment", "Synthetic contact details");
            await form.OnSubmit.InvokeAsync(editContext);
            Assert.Contains("Answers saved. You can return to this screening later.", page.ToHtmlString());

            Inject(unansweredQuestion, "Comment", "Budget context to finish later");

            await form.OnSubmit.InvokeAsync(editContext);
            var savedPage = page.ToHtmlString();
            Assert.Matches("(?s)Save answers.*role=\"status\">Selected answers saved.", savedPage);
            Assert.Contains("Budget context to finish later", savedPage);

            var screening = Assert.IsType<ArchitectScreening>(activator.Screening);
            var complete = EventCallback.Factory.Create(screening, () => InvokeAsync(screening, "CompleteAsync"));
            await complete.InvokeAsync();
            Assert.Contains("Answer all required questions before completing the screening.", page.ToHtmlString());

            var savedScreening = await client.GetFromJsonAsync<ScreeningSessionDto>($"/api/v1/cases/{caseId}/screening");
            Assert.NotNull(savedScreening);
            Assert.Null(savedScreening.CompletedAtUtc);
            var savedAnswer = Assert.Single(savedScreening.Answers);
            Assert.Equal("processes-personal-data", savedAnswer.QuestionKey);
            Assert.Equal("Yes", savedAnswer.Value);
            Assert.Equal("Synthetic contact details", savedAnswer.Comment);

            var savedCase = await GetCaseAsync(client, caseId);
            Assert.Equal(CaseStatus.Screening, savedCase.Status);
            Assert.Empty(savedCase.Tasks);

            foreach (var key in new[] { "processes-sensitive-data", "uses-external-supplier", "exceeds-demo-budget-threshold" })
            {
                var answer = answers[key];
                Assert.NotNull(answer);
                Inject(answer, "Value", "No");
            }

            await complete.InvokeAsync();
            var completedPage = page.ToHtmlString();
            Assert.Contains("Screening completed.", completedPage);
            Assert.Contains("GDPR review", completedPage);
        });

        var completedCase = await GetCaseAsync(client, caseId);
        Assert.Equal(CaseStatus.GovernanceReview, completedCase.Status);
        Assert.Equal(GovernanceRole.Gdpr, Assert.Single(completedCase.Tasks).Role);
    }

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
        Assert.Contains("Status: <strong>Waiting for information</strong>", casePage);
        Assert.Contains("<strong>Applicant</strong> is the next responsible role", casePage);
        Assert.Contains("Mark requested information supplied", casePage);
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
        var screeningPage = await client.GetStringAsync($"/cases/{waitingCaseId}");
        Assert.Contains("Status: <strong>Screening</strong>", screeningPage);
        Assert.Contains("<strong>Architect</strong> is the next responsible role", screeningPage);
        Assert.Contains("Screening in progress", screeningPage);
        Assert.Contains("Information received", screeningPage);

        var readyCaseId = await CreateReadyToCloseCaseAsync(client, "Case detail close");
        var adminPage = await client.GetStringAsync("/admin");
        Assert.Contains($"/cases/{readyCaseId}", adminPage);
        Assert.Contains("Ready to close", adminPage);
        var readyCasePage = await client.GetStringAsync($"/cases/{readyCaseId}");
        Assert.Contains("Status: <strong>Ready to close</strong>", readyCasePage);
        Assert.Contains("There are no open governance tasks.", readyCasePage);
        Assert.Contains("Demo Administrator action", readyCasePage);
        Assert.Contains(">Close case</button>", readyCasePage);
        var readyPage = CreateCaseDetailPage(scope.ServiceProvider, readyCaseId);

        await InvokeAsync(readyPage, "CloseCaseAsync");

        Assert.Equal(CaseStatus.Closed, (await GetCaseAsync(client, readyCaseId)).Status);
        var closedPage = await client.GetStringAsync($"/cases/{readyCaseId}");
        Assert.Contains("Screening completed", closedPage);
        Assert.Contains("All required tasks completed", closedPage);
        Assert.Contains("Case closed", closedPage);
        Assert.Contains("Status: <strong>Closed</strong>", closedPage);
        Assert.Contains("Case outcome", closedPage);
        Assert.Contains("This case is closed. No further action is required.", closedPage);
        Assert.DoesNotContain("What happens next", closedPage);
        Assert.DoesNotContain("ready for the next lifecycle decision", closedPage);
        Assert.DoesNotContain(">Close case</button>", closedPage);
        Assert.DoesNotContain("Mark requested information supplied", closedPage);
    }

    [Fact]
    public async Task Specialist_page_information_request_handler_pauses_its_open_task()
    {
        using var client = factory.CreateClient();
        var caseId = await CreateRoutedCaseAsync(client, "Specialist page request", sensitiveData: "Yes");
        var routedPage = await client.GetStringAsync($"/cases/{caseId}");
        Assert.Contains("Status: <strong>Governance review</strong>", routedPage);
        Assert.Contains("<strong>IT Security</strong> is the next responsible role", routedPage);
        Assert.Contains("2 open governance tasks", routedPage);
        Assert.Contains("GDPR review", routedPage);
        Assert.Contains("Due ", routedPage);
        Assert.Contains("Screening complete.", routedPage);
        Assert.Contains("Screening completed", routedPage);
        Assert.DoesNotContain("Synthetic screening context", routedPage);
        var screeningPage = await client.GetStringAsync($"/cases/{caseId}/screening");
        Assert.Contains("IT Security</strong>", screeningPage);
        var savedScreening = await client.GetStringAsync($"/api/v1/cases/{caseId}/screening");
        Assert.Contains("Synthetic screening context", savedScreening);
        var queuePage = await client.GetStringAsync("/tasks");
        Assert.Contains("GDPR review", queuePage);
        Assert.Contains("Complete task", queuePage);

        var caseDetail = await GetCaseAsync(client, caseId);
        var gdprTask = Assert.Single(caseDetail.Tasks, task => task.Role == GovernanceRole.Gdpr);
        using var scope = factory.Services.CreateScope();

        var page = new SpecialistQueue();
        Inject(page, "TaskWorkflowService", scope.ServiceProvider.GetRequiredService<TaskWorkflowService>());

        await InvokeAsync(page, "RequestInformationAsync", gdprTask.Id);

        var waitingCase = await GetCaseAsync(client, caseId);
        Assert.Equal(CaseStatus.WaitingForInformation, waitingCase.Status);
        Assert.Equal(1, waitingCase.OpenTaskCount);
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

    private static async Task<Guid> CreateRoutedCaseAsync(HttpClient client, string systemName, string sensitiveData = "No")
    {
        var caseId = await CreateSubmittedCaseAsync(client, systemName);
        (await client.PostAsync($"/api/v1/cases/{caseId}/screening/start", null)).EnsureSuccessStatusCode();
        (await client.PutAsJsonAsync($"/api/v1/cases/{caseId}/screening/answers", new
        {
            answers = new[]
            {
                new { questionKey = "processes-personal-data", value = "Yes", comment = (string?)"Synthetic screening context" },
                new { questionKey = "processes-sensitive-data", value = sensitiveData, comment = (string?)null },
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

    private sealed class FormComponentActivator : IComponentActivator
    {
        public EditForm? Form { get; private set; }
        public ArchitectScreening? Screening { get; private set; }

        public IComponent CreateInstance(Type componentType)
        {
            var component = (IComponent)Activator.CreateInstance(componentType)!;
            if (component is EditForm form)
            {
                Form = form;
            }
            else if (component is ArchitectScreening screening)
            {
                Screening = screening;
            }

            return component;
        }
    }

    private sealed class TestNavigationManager : NavigationManager
    {
        public TestNavigationManager()
        {
            Initialize("http://localhost/", "http://localhost/");
        }

        public string? Destination { get; private set; }

        protected override void NavigateToCore(string uri, bool forceLoad) => Destination = uri;
    }
}
