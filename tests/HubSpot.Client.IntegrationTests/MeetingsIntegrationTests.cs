namespace HubSpot.Client.IntegrationTests;

public class MeetingsIntegrationTests : IClassFixture<HubSpotIntegrationFixture>
{
    private readonly HubSpotIntegrationFixture _fixture;

    public MeetingsIntegrationTests(HubSpotIntegrationFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task ListAllAsync_DoesNotThrow()
    {
        _fixture.SkipIfNoToken();

        var count = 0;
        await foreach (var _ in _fixture.Client!.Crm.Meetings.ListAllAsync())
            count++;

        Assert.True(count >= 0);
    }
}
