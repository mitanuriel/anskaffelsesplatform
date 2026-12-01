using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace VejleProcurement.IntegrationTests.Cases;

public sealed class ResponseSecurityHeadersTests(ProcurementWebApplicationFactory factory)
    : IClassFixture<ProcurementWebApplicationFactory>
{
    [Fact]
    public async Task Html_documents_use_a_fresh_CSP_nonce_for_the_Blazor_import_map()
    {
        using var client = factory.CreateClient();
        using var home = await client.GetAsync("/");
        using var intake = await client.GetAsync("/cases/new");

        var homeNonce = await AssertDocumentPolicyAsync(home);
        var intakeNonce = await AssertDocumentPolicyAsync(intake);
        Assert.NotEqual(homeNonce, intakeNonce);
    }

    [Theory]
    [InlineData("/")]
    [InlineData("/api/v1/cases")]
    public async Task Responses_include_the_cross_origin_permissions_and_content_type_policies(string path)
    {
        using var client = factory.CreateClient();
        using var response = await client.GetAsync(path);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Assert.Equal("require-corp", Header(response, "Cross-Origin-Embedder-Policy"));
        Assert.Equal("same-origin", Header(response, "Cross-Origin-Opener-Policy"));
        Assert.Equal("same-origin", Header(response, "Cross-Origin-Resource-Policy"));
        Assert.Contains("camera=()", Header(response, "Permissions-Policy"), StringComparison.Ordinal);
        Assert.Contains("microphone=()", Header(response, "Permissions-Policy"), StringComparison.Ordinal);
        Assert.Equal("nosniff", Header(response, "X-Content-Type-Options"));
    }

    [Fact]
    public async Task Case_intake_text_renders_as_text_on_the_case_detail_page()
    {
        using var client = factory.CreateClient();
        const string systemName = "Demo <strong>Work orders</strong> & maps";

        using var createResponse = await client.PostAsJsonAsync("/api/v1/cases", new
        {
            applicantInitials = "EK",
            systemName,
            purpose = "Coordinate governance tasks for a synthetic intake."
        });
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        using var submittedCase = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync());
        var caseId = submittedCase.RootElement.GetProperty("id").GetGuid();
        using var pageResponse = await client.GetAsync($"/cases/{caseId}");
        Assert.Equal(HttpStatusCode.OK, pageResponse.StatusCode);

        var page = await pageResponse.Content.ReadAsStringAsync();
        Assert.Contains("Demo &lt;strong&gt;Work orders&lt;/strong&gt; &amp; maps", page, StringComparison.Ordinal);
        Assert.DoesNotContain(systemName, page, StringComparison.Ordinal);
    }

    private static async Task<string> AssertDocumentPolicyAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var policy = Header(response, "Content-Security-Policy");
        Assert.Contains("base-uri 'self'", policy, StringComparison.Ordinal);
        Assert.Contains("default-src 'self'", policy, StringComparison.Ordinal);
        Assert.Contains("object-src 'none'", policy, StringComparison.Ordinal);
        Assert.Contains("form-action 'self'", policy, StringComparison.Ordinal);
        Assert.Contains("frame-ancestors 'none'", policy, StringComparison.Ordinal);
        Assert.Contains("connect-src 'self'", policy, StringComparison.Ordinal);
        Assert.DoesNotContain("'unsafe-inline'", policy, StringComparison.Ordinal);

        var scriptPolicy = Regex.Match(policy, @"script-src 'self' 'nonce-([^']+)'");
        Assert.True(scriptPolicy.Success);
        var nonce = scriptPolicy.Groups[1].Value;
        Assert.Equal(32, Convert.FromBase64String(nonce).Length);

        var page = await response.Content.ReadAsStringAsync();
        var importMap = Regex.Match(page, """<script\b(?=[^>]*\btype="importmap")[^>]*\bnonce="([^"]+)"[^>]*>""");
        Assert.True(importMap.Success);
        Assert.Equal(nonce, WebUtility.HtmlDecode(importMap.Groups[1].Value));
        return nonce;
    }

    private static string Header(HttpResponseMessage response, string name)
        => Assert.Single(response.Headers.GetValues(name));
}
