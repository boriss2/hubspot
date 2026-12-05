namespace HubSpot.Client.IntegrationTests;

public class ContactsIntegrationTests : IClassFixture<HubSpotIntegrationFixture>
{
    private readonly HubSpotIntegrationFixture _fixture;

    public ContactsIntegrationTests(HubSpotIntegrationFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task ListAllAsync_ReturnsContacts()
    {
        _fixture.SkipIfNoToken();

        var contacts = new List<string>();
        await foreach (var contact in _fixture.Client!.Crm.Contacts.ListAllAsync())
            contacts.Add(contact.Id);

        Assert.NotEmpty(contacts);
    }

    [SkippableFact]
    public async Task ListAllAsync_WithPageSizeOne_FollowsCursorAcrossMultiplePages()
    {
        _fixture.SkipIfNoToken();

        var contacts = new List<string>();
        await foreach (var contact in _fixture.Client!.Crm.Contacts.ListAllAsync(pageSize: 1))
            contacts.Add(contact.Id);

        Skip.IfNot(contacts.Count >= 2, "Need at least 2 contacts in this account to exercise real pagination.");
        Assert.Equal(contacts.Count, contacts.Distinct().Count());
    }
}
