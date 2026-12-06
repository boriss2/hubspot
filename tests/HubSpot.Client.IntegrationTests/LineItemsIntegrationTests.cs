namespace HubSpot.Client.IntegrationTests;

public class LineItemsIntegrationTests : IClassFixture<HubSpotIntegrationFixture>
{
    private readonly HubSpotIntegrationFixture _fixture;

    public LineItemsIntegrationTests(HubSpotIntegrationFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task ListAllAsync_DoesNotThrow()
    {
        _fixture.SkipIfNoToken();

        var count = 0;
        await foreach (var _ in _fixture.Client!.Crm.LineItems.ListAllAsync())
            count++;

        Assert.True(count >= 0);
    }
}
