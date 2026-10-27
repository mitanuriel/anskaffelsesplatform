using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using VejleProcurement.Application.Documents;
using VejleProcurement.IntegrationTests.Cases;
using VejleProcurement.Infrastructure.Persistence;

namespace VejleProcurement.IntegrationTests.Documents;

public sealed class DocumentReferenceServiceTests(ProcurementWebApplicationFactory factory)
    : IClassFixture<ProcurementWebApplicationFactory>
{
    [Fact]
    public async Task Add_persists_reference_metadata_and_returns_it_for_the_case()
    {
        using var client = factory.CreateClient();
        var caseId = await CreateCaseAsync(client);

        using (var scope = factory.Services.CreateScope())
        {
            var addService = scope.ServiceProvider.GetRequiredService<DocumentReferenceService>();
            var addResult = await addService.AddAsync(
                caseId,
                new AddDocumentReferenceCommand(
                    "Data-processing agreement",
                    "Agreement",
                    "esdh:2026-42"),
                CancellationToken.None);

            Assert.True(addResult.IsSuccess);
            Assert.NotNull(addResult.Reference);
            Assert.Equal("Data-processing agreement", addResult.Reference.DisplayName);
        }

        using var verificationScope = factory.Services.CreateScope();
        var dbContext = verificationScope.ServiceProvider.GetRequiredService<ProcurementDbContext>();
        var persistedReference = await dbContext.DocumentReferences.SingleAsync(reference => reference.CaseId == caseId);
        Assert.Equal("Agreement", persistedReference.DocumentType);
        Assert.Equal("esdh:2026-42", persistedReference.ExternalReference);

        var queryService = verificationScope.ServiceProvider.GetRequiredService<DocumentReferenceService>();
        var references = await queryService.GetForCaseAsync(caseId, CancellationToken.None);
        var returnedReference = Assert.Single(references);
        Assert.Equal(persistedReference.Id, returnedReference.Id);
        Assert.Equal(persistedReference.AddedAtUtc, returnedReference.AddedAtUtc);
    }

    [Fact]
    public async Task Add_rejects_missing_metadata_without_persisting_a_reference()
    {
        using var client = factory.CreateClient();
        var caseId = await CreateCaseAsync(client);

        using var scope = factory.Services.CreateScope();
        var documentReferenceService = scope.ServiceProvider.GetRequiredService<DocumentReferenceService>();
        var addResult = await documentReferenceService.AddAsync(
            caseId,
            new AddDocumentReferenceCommand("", "", ""),
            CancellationToken.None);

        Assert.False(addResult.IsSuccess);
        Assert.Contains(nameof(AddDocumentReferenceCommand.DisplayName), addResult.Errors.Keys);
        Assert.Contains(nameof(AddDocumentReferenceCommand.DocumentType), addResult.Errors.Keys);
        Assert.Contains(nameof(AddDocumentReferenceCommand.ExternalReference), addResult.Errors.Keys);

        var dbContext = scope.ServiceProvider.GetRequiredService<ProcurementDbContext>();
        Assert.Empty(await dbContext.DocumentReferences.Where(reference => reference.CaseId == caseId).ToListAsync());
    }

    private static async Task<Guid> CreateCaseAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/api/v1/cases", new
        {
            applicantInitials = "EK",
            systemName = "Document reference demo",
            purpose = "Verify that reference metadata is stored without a file upload."
        });
        response.EnsureSuccessStatusCode();

        using var responseDocument = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        return responseDocument.RootElement.GetProperty("id").GetGuid();
    }
}
