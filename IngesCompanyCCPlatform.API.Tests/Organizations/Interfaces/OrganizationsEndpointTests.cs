
using System.Net;
using System.Net.Http.Json;
using IngesCompanyCCPlatform.API.Tests.Shared.Infrastructure;

namespace IngesCompanyCCPlatform.API.Tests.Organizations.Interfaces;

/// <summary>
/// Integration tests for the Organizations REST endpoints.
/// </summary>
public class OrganizationsEndpointTests : IClassFixture<PlatformApiFactory>
{
    private readonly PlatformApiFactory _factory;

    public OrganizationsEndpointTests(PlatformApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task RegisteringOrganizationReturnsCreated()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/organizations", new
        {
            legalName = "Laboratorios Andinos S.A.C.",
            ruc = "20123456781",
            region = "Lima",
            ownerName = "Carlos Medina"
        });

        var responseBody = await response.Content.ReadAsStringAsync();

        Assert.True(
            response.StatusCode == HttpStatusCode.Created,
            $"Expected Created, but received {(int)response.StatusCode} ({response.StatusCode}). Response: {responseBody}");
    }

    [Fact]
    public async Task RegisteringOrganizationWithDuplicateRucReturnsConflict()
    {
        using var client = _factory.CreateClient();

        var body = new
        {
            legalName = "Laboratorios Andinos S.A.C.",
            ruc = "20123456789",
            region = "Lima",
            ownerName = "Carlos Medina"
        };

        var firstResponse = await client.PostAsJsonAsync("/api/v1/organizations", body);
        var secondResponse = await client.PostAsJsonAsync("/api/v1/organizations", body);

        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
    }

    [Fact]
    public async Task GettingOrganizationByRucReturnsOk()
    {
        using var client = _factory.CreateClient();

        await client.PostAsJsonAsync("/api/v1/organizations", new
        {
            legalName = "Laboratorios Andinos S.A.C.",
            ruc = "20123456783",
            region = "Lima",
            ownerName = "Carlos Medina"
        });

        var response = await client.GetAsync("/api/v1/organizations?ruc=20123456783");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var organizations = await response.Content
            .ReadFromJsonAsync<List<OrganizationResponse>>();

        var organization = Assert.Single(organizations!);
        Assert.Equal("20123456783", organization.Ruc);
    }

    [Fact]
    public async Task ListingOrganizationsWithoutAuthenticationReturnsUnauthorized()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/v1/organizations");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GettingNonexistentOrganizationReturnsNotFound()
    {
        using var client = await _factory.CreateAuthenticatedClientAsync(
            "organization.reader@andinos.com.pe");

        var response = await client.GetAsync("/api/v1/organizations/999999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private sealed record OrganizationResponse(
        string LegalName,
        string Ruc,
        string? Region,
        string OwnerName);
}
