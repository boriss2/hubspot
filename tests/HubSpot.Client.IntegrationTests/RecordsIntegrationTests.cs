namespace HubSpot.Client.IntegrationTests;

/// <summary>
/// Exercises the generic records facade against a standard object type
/// ("contacts") to prove the runtime-objectType plumbing works correctly — the
/// test account has no custom object type defined to exercise the actual custom-
/// object use case this facade exists for, but the endpoint is identical either way.
/// </summary>
public class RecordsIntegrationTests : IClassFixture<HubSpotIntegrationFixture>
{
    private readonly HubSpotIntegrationFixture _fixture;

    public RecordsIntegrationTests(HubSpotIntegrationFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task ListAllAsync_ForContactsObjectType_ReturnsContacts()
    {
        _fixture.SkipIfNoToken();

        var ids = new List<string>();
        await foreach (var record in _fixture.Client!.Crm.Records.ListAllAsync("contacts"))
            ids.Add(record.Id);

        Assert.NotEmpty(ids);
    }
}
