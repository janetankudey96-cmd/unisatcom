using System.Net;

namespace UniSatCom.Retailer.IntegrationTests;

public sealed class FoundationEndpointTests : IClassFixture<FoundationWebApplicationFactory>
{
    private readonly HttpClient _client;

    public FoundationEndpointTests(FoundationWebApplicationFactory factory) => _client = factory.CreateClient();

    [Fact]
    public async Task StatusEndpointIdentifiesBusinessFeaturesAsDisabled()
    {
        using var response = await _client.GetAsync("/api/v1/system/status");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var payload = await response.Content.ReadAsStringAsync();
        Assert.Contains("businessFeaturesEnabled", payload, StringComparison.Ordinal);
        Assert.Contains("false", payload, StringComparison.Ordinal);
    }

    [Fact]
    public async Task LivenessEndpointDoesNotRequireDatabase()
    {
        using var response = await _client.GetAsync("/health/live");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
