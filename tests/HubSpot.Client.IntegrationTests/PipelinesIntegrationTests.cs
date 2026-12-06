namespace HubSpot.Client.IntegrationTests;

/// <summary>
/// Exercises the thin pass-through facade member — <c>Crm.Pipelines</c> is the raw
/// generated interface, scoped per object type with no pagination (pipeline counts
/// are small, unlike the forward-paged CRM object lists).
/// </summary>
public class PipelinesIntegrationTests : IClassFixture<HubSpotIntegrationFixture>
{
    private readonly HubSpotIntegrationFixture _fixture;

    public PipelinesIntegrationTests(HubSpotIntegrationFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task GetAll_ForDeals_ReturnsDefaultPipeline()
    {
        _fixture.SkipIfNoToken();

        var response = await _fixture.Client!.Crm.Pipelines.Get_crm_pipelines_202603_objectType_getAllAsync(
            "deals", CancellationToken.None);

        Assert.NotEmpty(response.Results);
    }
}
