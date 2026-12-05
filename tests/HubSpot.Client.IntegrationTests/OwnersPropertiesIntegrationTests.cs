namespace HubSpot.Client.IntegrationTests;

/// <summary>
/// Exercises the thin pass-through facade members — <c>Crm.Owners</c>/<c>Crm.Properties</c>
/// are the raw generated interfaces, not wrapped with paging/exception translation.
/// </summary>
public class OwnersPropertiesIntegrationTests : IClassFixture<HubSpotIntegrationFixture>
{
    private readonly HubSpotIntegrationFixture _fixture;

    public OwnersPropertiesIntegrationTests(HubSpotIntegrationFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task Owners_GetPage_DoesNotThrow()
    {
        _fixture.SkipIfNoToken();

        var page = await _fixture.Client!.Crm.Owners.Get_crm_owners_202603__crm_owners_v3Async(
            after: null, archived: false, email: null, limit: null, CancellationToken.None);

        Assert.NotNull(page.Results);
    }

    [SkippableFact]
    public async Task Properties_GetForContacts_ReturnsKnownProperties()
    {
        _fixture.SkipIfNoToken();

        var page = await _fixture.Client!.Crm.Properties.Get_crm_properties_202603_objectType__crm_properties_202509_objectTypeAsync(
            objectType: "contacts", archived: false, dataSensitivity: null, locale: null, properties: null,
            CancellationToken.None);

        Assert.Contains(page.Results, p => p.Name == "email");
    }
}
