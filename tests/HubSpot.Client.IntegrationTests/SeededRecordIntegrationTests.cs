using System.Globalization;

namespace HubSpot.Client.IntegrationTests;

/// <summary>
/// Creates a sample record per object type, reads it back through the facade,
/// asserts on the mapped values, then archives it. Needs write scopes.
/// </summary>
public class SeededRecordIntegrationTests : IClassFixture<HubSpotIntegrationFixture>
{
    private readonly HubSpotIntegrationFixture _fixture;

    public SeededRecordIntegrationTests(HubSpotIntegrationFixture fixture)
    {
        _fixture = fixture;
    }

    private static string UniqueName() => $"it-{Guid.NewGuid():N}";

    private static string Now() => DateTimeOffset.UtcNow.ToUnixTimeMilliseconds().ToString(CultureInfo.InvariantCulture);

    [SkippableFact]
    public async Task Ticket_SeededRecord_IsListedWithItsProperties()
    {
        _fixture.SkipIfNoToken();
        var client = _fixture.GetService<HubSpot.CRM.Tickets.ITicketsClient>();
        var name = UniqueName();
        var properties = new Dictionary<string, string>
        {
            ["subject"] = name,
            ["hs_pipeline"] = "0",
            ["hs_pipeline_stage"] = "1",
        };

        var created = await client.Post_crm_objects_202603_tickets_createAsync(
            new HubSpot.CRM.Tickets.SimplePublicObjectInputForCreate { Properties = properties }, CancellationToken.None);
        try
        {
            var found = new List<HubSpot.CRM.Tickets.SimplePublicObjectWithAssociations>();
            await foreach (var item in _fixture.Client!.Crm.Tickets.ListAllAsync(properties: properties.Keys))
                if (item.Id == created.Id)
                    found.Add(item);

            var record = Assert.Single(found);
            Assert.Equal(name, record.Properties["subject"]);
        }
        finally
        {
            await client.Delete_crm_objects_202603_tickets_ticketId_archiveAsync(created.Id, CancellationToken.None);
        }
    }

    [SkippableFact]
    public async Task Product_SeededRecord_IsListedWithItsProperties()
    {
        _fixture.SkipIfNoToken();
        var client = _fixture.GetService<HubSpot.CRM.Products.IProductsClient>();
        var name = UniqueName();
        var properties = new Dictionary<string, string>
        {
            ["name"] = name,
            ["price"] = "10",
        };

        var created = await client.Post_crm_objects_202603_products_createAsync(
            new HubSpot.CRM.Products.SimplePublicObjectInputForCreate { Properties = properties }, CancellationToken.None);
        try
        {
            var found = new List<HubSpot.CRM.Products.SimplePublicObjectWithAssociations>();
            await foreach (var item in _fixture.Client!.Crm.Products.ListAllAsync(properties: properties.Keys))
                if (item.Id == created.Id)
                    found.Add(item);

            var record = Assert.Single(found);
            Assert.Equal(name, record.Properties["name"]);
        }
        finally
        {
            await client.Delete_crm_objects_202603_products_productId_archiveAsync(created.Id, CancellationToken.None);
        }
    }

    [SkippableFact]
    public async Task LineItem_SeededRecord_IsListedWithItsProperties()
    {
        _fixture.SkipIfNoToken();
        var client = _fixture.GetService<HubSpot.CRM.LineItems.ILineItemsClient>();
        var name = UniqueName();
        var properties = new Dictionary<string, string>
        {
            ["name"] = name,
            ["quantity"] = "2",
            ["price"] = "5",
        };

        var created = await client.Post_crm_objects_202603_line_items_createAsync(
            new HubSpot.CRM.LineItems.SimplePublicObjectInputForCreate { Properties = properties }, CancellationToken.None);
        try
        {
            var found = new List<HubSpot.CRM.LineItems.SimplePublicObjectWithAssociations>();
            await foreach (var item in _fixture.Client!.Crm.LineItems.ListAllAsync(properties: properties.Keys))
                if (item.Id == created.Id)
                    found.Add(item);

            var record = Assert.Single(found);
            Assert.Equal(name, record.Properties["name"]);
        }
        finally
        {
            await client.Delete_crm_objects_202603_line_items_lineItemId_archiveAsync(created.Id, CancellationToken.None);
        }
    }

    [SkippableFact]
    public async Task Quote_SeededRecord_IsListedWithItsProperties()
    {
        _fixture.SkipIfNoToken();
        var client = _fixture.GetService<HubSpot.CRM.Quotes.IQuotesClient>();
        var name = UniqueName();
        var properties = new Dictionary<string, string>
        {
            ["hs_title"] = name,
            ["hs_expiration_date"] = "2030-01-01",
        };

        var created = await client.Post_crm_objects_202603_quotes_createAsync(
            new HubSpot.CRM.Quotes.SimplePublicObjectInputForCreate { Properties = properties }, CancellationToken.None);
        try
        {
            var found = new List<HubSpot.CRM.Quotes.SimplePublicObjectWithAssociations>();
            await foreach (var item in _fixture.Client!.Crm.Quotes.ListAllAsync(properties: properties.Keys))
                if (item.Id == created.Id)
                    found.Add(item);

            var record = Assert.Single(found);
            Assert.Equal(name, record.Properties["hs_title"]);
        }
        finally
        {
            await client.Delete_crm_objects_202603_quotes_quoteId_archiveAsync(created.Id, CancellationToken.None);
        }
    }

    [SkippableFact]
    public async Task Call_SeededRecord_IsListedWithItsProperties()
    {
        _fixture.SkipIfNoToken();
        var client = _fixture.GetService<HubSpot.CRM.Calls.ICallsClient>();
        var name = UniqueName();
        var properties = new Dictionary<string, string>
        {
            ["hs_call_title"] = name,
            ["hs_timestamp"] = Now(),
        };

        var created = await client.Post_crm_objects_202603_calls_createAsync(
            new HubSpot.CRM.Calls.SimplePublicObjectInputForCreate { Properties = properties }, CancellationToken.None);
        try
        {
            var found = new List<HubSpot.CRM.Calls.SimplePublicObjectWithAssociations>();
            await foreach (var item in _fixture.Client!.Crm.Calls.ListAllAsync(properties: properties.Keys))
                if (item.Id == created.Id)
                    found.Add(item);

            var record = Assert.Single(found);
            Assert.Equal(name, record.Properties["hs_call_title"]);
        }
        finally
        {
            await client.Delete_crm_objects_202603_calls_callId_archiveAsync(created.Id, CancellationToken.None);
        }
    }

    [SkippableFact]
    public async Task Email_SeededRecord_IsListedWithItsProperties()
    {
        _fixture.SkipIfNoToken();
        var client = _fixture.GetService<HubSpot.CRM.Emails.IEmailsClient>();
        var name = UniqueName();
        var properties = new Dictionary<string, string>
        {
            ["hs_email_subject"] = name,
            ["hs_email_direction"] = "EMAIL",
            ["hs_timestamp"] = Now(),
        };

        var created = await client.Post_crm_objects_202603_emails_createAsync(
            new HubSpot.CRM.Emails.SimplePublicObjectInputForCreate { Properties = properties }, CancellationToken.None);
        try
        {
            var found = new List<HubSpot.CRM.Emails.SimplePublicObjectWithAssociations>();
            await foreach (var item in _fixture.Client!.Crm.Emails.ListAllAsync(properties: properties.Keys))
                if (item.Id == created.Id)
                    found.Add(item);

            var record = Assert.Single(found);
            Assert.Equal(name, record.Properties["hs_email_subject"]);
        }
        finally
        {
            await client.Delete_crm_objects_202603_emails_emailId_archiveAsync(created.Id, CancellationToken.None);
        }
    }

    [SkippableFact]
    public async Task Meeting_SeededRecord_IsListedWithItsProperties()
    {
        _fixture.SkipIfNoToken();
        var client = _fixture.GetService<HubSpot.CRM.Meetings.IMeetingsClient>();
        var name = UniqueName();
        var properties = new Dictionary<string, string>
        {
            ["hs_meeting_title"] = name,
            ["hs_timestamp"] = Now(),
        };

        var created = await client.Post_crm_objects_202603_meetings_createAsync(
            new HubSpot.CRM.Meetings.SimplePublicObjectInputForCreate { Properties = properties }, CancellationToken.None);
        try
        {
            var found = new List<HubSpot.CRM.Meetings.SimplePublicObjectWithAssociations>();
            await foreach (var item in _fixture.Client!.Crm.Meetings.ListAllAsync(properties: properties.Keys))
                if (item.Id == created.Id)
                    found.Add(item);

            var record = Assert.Single(found);
            Assert.Equal(name, record.Properties["hs_meeting_title"]);
        }
        finally
        {
            await client.Delete_crm_objects_202603_meetings_meetingId_archiveAsync(created.Id, CancellationToken.None);
        }
    }

    [SkippableFact]
    public async Task Task_SeededRecord_IsListedWithItsProperties()
    {
        _fixture.SkipIfNoToken();
        var client = _fixture.GetService<HubSpot.CRM.Tasks.ITasksClient>();
        var name = UniqueName();
        var properties = new Dictionary<string, string>
        {
            ["hs_task_subject"] = name,
            ["hs_timestamp"] = Now(),
        };

        var created = await client.Post_crm_objects_202603_tasks_createAsync(
            new HubSpot.CRM.Tasks.SimplePublicObjectInputForCreate { Properties = properties }, CancellationToken.None);
        try
        {
            var found = new List<HubSpot.CRM.Tasks.SimplePublicObjectWithAssociations>();
            await foreach (var item in _fixture.Client!.Crm.Tasks.ListAllAsync(properties: properties.Keys))
                if (item.Id == created.Id)
                    found.Add(item);

            var record = Assert.Single(found);
            Assert.Equal(name, record.Properties["hs_task_subject"]);
        }
        finally
        {
            await client.Delete_crm_objects_202603_tasks_taskId_archiveAsync(created.Id, CancellationToken.None);
        }
    }

    [SkippableFact]
    public async Task Lead_SeededRecord_IsListedWithItsProperties()
    {
        _fixture.SkipIfNoToken();
        var contacts = _fixture.GetService<HubSpot.CRM.Contacts.IContactsClient>();
        var leads = _fixture.GetService<HubSpot.CRM.Leads.ILeadsClient>();
        var name = UniqueName();

        // A lead cannot exist on its own: it needs a primary contact.
        var contact = await contacts.Post_crm_objects_202603_contacts_createAsync(
            new HubSpot.CRM.Contacts.SimplePublicObjectInputForCreate
            {
                Properties = new Dictionary<string, string> { ["email"] = $"{name}@example.com" },
            },
            CancellationToken.None);
        try
        {
            var created = await leads.Post_crm_objects_202603_leads_createAsync(
                new HubSpot.CRM.Leads.SimplePublicObjectInputForCreate
                {
                    Properties = new Dictionary<string, string> { ["hs_lead_name"] = name },
                    Associations =
                    [
                        new HubSpot.CRM.Leads.PublicAssociationsForObject
                        {
                            To = new HubSpot.CRM.Leads.PublicObjectId { Id = contact.Id },
                            Types =
                            [
                                new HubSpot.CRM.Leads.AssociationSpec
                                {
                                    AssociationCategory = HubSpot.CRM.Leads.AssociationSpecAssociationCategory.HUBSPOT_DEFINED,
                                    AssociationTypeId = 578, // lead -> primary contact
                                },
                            ],
                        },
                    ],
                },
                CancellationToken.None);
            try
            {
                var found = new List<HubSpot.CRM.Leads.SimplePublicObjectWithAssociations>();
                await foreach (var item in _fixture.Client!.Crm.Leads.ListAllAsync(properties: ["hs_lead_name"]))
                    if (item.Id == created.Id)
                        found.Add(item);

                var record = Assert.Single(found);
                Assert.Equal(name, record.Properties["hs_lead_name"]);
            }
            finally
            {
                await leads.Delete_crm_objects_202603_leads_leadsId_archiveAsync(created.Id, CancellationToken.None);
            }
        }
        finally
        {
            await contacts.Delete_crm_objects_202603_contacts_contactId_archiveAsync(contact.Id, CancellationToken.None);
        }
    }
}
