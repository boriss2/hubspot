namespace HubSpot.Client.IntegrationTests;

public class AssociationsIntegrationTests : IClassFixture<HubSpotIntegrationFixture>
{
    private readonly HubSpotIntegrationFixture _fixture;

    public AssociationsIntegrationTests(HubSpotIntegrationFixture fixture)
    {
        _fixture = fixture;
    }

    [SkippableFact]
    public async Task ListAllAsync_InvalidToObjectType_ThrowsHubSpotExceptionWithClientErrorStatus()
    {
        _fixture.SkipIfNoToken();
        var client = _fixture.Client!;

        string? contactId = null;
        await foreach (var contact in client.Crm.Contacts.ListAllAsync())
        {
            contactId = contact.Id;
            break;
        }
        Skip.IfNot(contactId is not null, "No contacts in this HubSpot account to test associations against.");

        var ex = await Assert.ThrowsAsync<HubSpotException>(async () =>
        {
            await foreach (var _ in client.Crm.Associations.ListAllAsync(
                "contacts", contactId!, "not_a_real_object_type"))
            {
            }
        });

        // Confirms the real HubSpot error response for this group's own
        // HubSpot.CRM.Associations.ApiException got translated into our unified
        // HubSpotException, not left as the raw generated exception type.
        Assert.InRange(ex.StatusCode, 400, 499);
    }
}
