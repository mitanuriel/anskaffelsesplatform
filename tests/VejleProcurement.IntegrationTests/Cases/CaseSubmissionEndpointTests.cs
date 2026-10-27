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
    public async Task Post_with_required_case_details_creates_a_submitted_case()
    {
        using var client = factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/cases", new
        {
            applicantInitials = "EK",
            systemName = "Demo acquisition platform",
            purpose = "Coordinate governance tasks for a proposed SaaS acquisition.",
            departmentLocation = "Digitalisation",
            supplier = "Demo supplier",
            dataCategories = "Contact details",
            budget = 75000m,
            timeline = "Q1"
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
