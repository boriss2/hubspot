namespace HubSpot.Client.IntegrationTests;

public class QuotesIntegrationTests : IClassFixture<HubSpotIntegrationFixture>
{
    private readonly HubSpotIntegrationFixture _fixture;

    public QuotesIntegrationTests(HubSpotIntegrationFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task ListAllAsync_DoesNotThrow()
    {
        _fixture.SkipIfNoToken();

        var count = 0;
        await foreach (var _ in _fixture.Client!.Crm.Quotes.ListAllAsync())
            count++;

        Assert.True(count >= 0);
    }
}
