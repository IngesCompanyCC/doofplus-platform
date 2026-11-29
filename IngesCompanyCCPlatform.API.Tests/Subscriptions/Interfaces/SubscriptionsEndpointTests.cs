using System.Net;
using System.Net.Http.Json;
using IngesCompanyCCPlatform.API.Tests.Shared.Infrastructure;

namespace IngesCompanyCCPlatform.API.Tests.Subscriptions.Interfaces;

/// <summary>
///     Integration tests for the Subscriptions REST endpoints.
/// </summary>
public class SubscriptionsEndpointTests : IClassFixture<PlatformApiFactory>
{
    private readonly PlatformApiFactory _factory;

    public SubscriptionsEndpointTests(PlatformApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task CreatingSubscriptionForNonexistentOrganizationReturnsNotFound()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/v1/subscriptions", new
        {
            organizationId = 999999,
            planId = 1,
            billingCycle = "Monthly",
            cardBrand = "Visa",
            cardLast4 = "4242",
            cardExpiry = "08/2028",
            billingEmail = "billing@andinos.com.pe"
        });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}