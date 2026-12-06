namespace HubSpot.Client.IntegrationTests;

/// <summary>
/// Exercises the thin pass-through facade member — <c>Crm.Schemas</c> is the raw
/// generated interface for listing custom object type definitions.
/// </summary>
public class SchemasIntegrationTests : IClassFixture<HubSpotIntegrationFixture>
{
    private readonly HubSpotIntegrationFixture _fixture;

    public SchemasIntegrationTests(HubSpotIntegrationFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task GetAll_DoesNotThrow()
    {
        _fixture.SkipIfNoToken();

        var response = await _fixture.Client!.Crm.Schemas.Get_crmObjectSchemas_202603_schemas_getAllAsync(
            archived: false, includeAssociationDefinitions: null, includeAuditMetadata: null,
            includePropertyDefinitions: null, CancellationToken.None);

        Assert.NotNull(response.Results);
    }
}
