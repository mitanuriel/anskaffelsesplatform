using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using VejleProcurement.Application.Cases;
using VejleProcurement.Domain.Enums;
using VejleProcurement.Infrastructure.Persistence;

namespace VejleProcurement.IntegrationTests.Cases;

public sealed class CaseSubmissionEndpointTests(ProcurementWebApplicationFactory factory)
    : IClassFixture<ProcurementWebApplicationFactory>
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() }
    };

    [Fact]
    public async Task Post_creates_a_submitted_case_and_round_trips_all_optional_details()
    {
        using var client = factory.CreateClient();
        const string departmentLocation = "Digitalisation";
        const string supplier = "Demo supplier";
        const string dataCategories = "Contact details";
        const decimal budget = 75000.25m;
        const string timeline = "Q1";

        var response = await client.PostAsJsonAsync("/api/v1/cases", new
        {
            applicantInitials = "EK",
            systemName = "Demo acquisition platform",
            purpose = "Coordinate governance tasks for a proposed SaaS acquisition.",
            departmentLocation,
            supplier,
            dataCategories,
            budget,
            timeline
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var responseJson = await response.Content.ReadAsStringAsync();
        Assert.Contains("\"status\":\"Submitted\"", responseJson, StringComparison.Ordinal);

        var submittedCase = JsonSerializer.Deserialize<CaseSummaryDto>(responseJson, JsonOptions);
        Assert.NotNull(submittedCase);
        Assert.Matches("^VK-\\d{4}-[A-F0-9]{32}$", submittedCase.CaseNumber);
        Assert.Equal(CaseStatus.Submitted, submittedCase.Status);
        Assert.Equal("Architect", submittedCase.NextResponsibleRole);
        Assert.Equal(0, submittedCase.OpenTaskCount);

        var caseDetail = await client.GetFromJsonAsync<CaseDetailDto>($"/api/v1/cases/{submittedCase.Id}", JsonOptions);
        Assert.NotNull(caseDetail);
        Assert.Equal(departmentLocation, caseDetail.DepartmentLocation);
        Assert.Equal(supplier, caseDetail.Supplier);
        Assert.Equal(dataCategories, caseDetail.DataCategories);
        Assert.Equal(budget, caseDetail.Budget);
        Assert.Equal(timeline, caseDetail.Timeline);

        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ProcurementDbContext>();
        var persistedCase = await dbContext.Cases
            .Include(caseItem => caseItem.History)
            .SingleAsync(caseItem => caseItem.Id == submittedCase.Id);

        var historyEvent = Assert.Single(persistedCase.History);
        Assert.Equal("CaseSubmitted", historyEvent.EventType);
        Assert.Equal(CaseStatus.Draft, historyEvent.PreviousStatus);
        Assert.Equal(CaseStatus.Submitted, historyEvent.NewStatus);
    }

    [Fact]
    public async Task Post_without_required_details_returns_validation_problem()
    {
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/cases", new
        {
            applicantInitials = "",
            systemName = "",
            purpose = ""
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Equal("Case submission failed validation.", problem.Title);
        Assert.Equal(StatusCodes.Status400BadRequest, problem.Status);
        Assert.Contains(nameof(CreateProcurementCaseCommand.ApplicantInitials), problem.Errors.Keys);
        Assert.Contains(nameof(CreateProcurementCaseCommand.SystemName), problem.Errors.Keys);
        Assert.Contains(nameof(CreateProcurementCaseCommand.Purpose), problem.Errors.Keys);
    }

    [Theory]
    [InlineData("EK")]
    [InlineData("ÆØ")]
    [InlineData("A.B.")]
    [InlineData("A-B")]
    [InlineData("A B")]
    public async Task Post_with_supported_initials_creates_a_case(string applicantInitials)
    {
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/cases", new
        {
            applicantInitials,
            systemName = $"Initials format {applicantInitials}",
            purpose = "Verify the defined project initials policy."
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var submittedCase = await response.Content.ReadFromJsonAsync<CaseSummaryDto>(JsonOptions);
        Assert.NotNull(submittedCase);

        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ProcurementDbContext>();
        var persistedCase = await dbContext.Cases.SingleAsync(caseItem => caseItem.Id == submittedCase.Id);
        Assert.Equal(applicantInitials, persistedCase.ApplicantInitials);
    }

    [Theory]
    [InlineData("E2")]
    [InlineData("E@K")]
    [InlineData("-EK")]
    [InlineData("EK_")]
    [InlineData("EK\n")]
    public async Task Post_with_unsupported_initials_returns_a_field_validation_problem(string applicantInitials)
    {
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/cases", new
        {
            applicantInitials,
            systemName = "Invalid initials format",
            purpose = "Verify initials validation."
        });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var problem = await response.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.NotNull(problem);
        Assert.Contains(nameof(CreateProcurementCaseCommand.ApplicantInitials), problem.Errors.Keys);
        Assert.Contains(
            "Applicant initials may contain letters, spaces, periods, and hyphens only.",
            problem.Errors[nameof(CreateProcurementCaseCommand.ApplicantInitials)]);
    }
}

public sealed class ProcurementWebApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string _databasePath = Path.Combine(
        Path.GetTempPath(),
        $"vejle-procurement-tests-{Guid.NewGuid():N}.db");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<ProcurementDbContext>>();
            services.AddDbContext<ProcurementDbContext>(options =>
                options.UseSqlite($"Data Source={_databasePath}"));
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);

        if (disposing && File.Exists(_databasePath))
        {
            File.Delete(_databasePath);
        }
    }
}
