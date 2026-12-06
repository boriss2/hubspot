using HubSpot.Auth.Oauth;
using HubSpot.CRM.CrmOwners;
using HubSpot.CRM.Properties;

namespace HubSpot.Client;

/// <summary>
/// The entry point for consuming HubSpot.Client: exposes <see cref="Crm"/> and
/// <see cref="Oauth"/> facades so callers never need to reference the generated
/// <c>HubSpot.&lt;Group&gt;.&lt;Name&gt;</c> namespaces directly.
/// </summary>
public sealed class HubSpotClient
{
    /// <summary>
    /// CRM data access (notes, contacts, companies, deals, associations, tickets,
    /// products, line items, quotes, calls, emails, meetings, tasks, owners, properties).
    /// </summary>
    public CrmFacade Crm { get; }

    /// <summary>OAuth token exchange/introspection — a bootstrap concern, not a CRM resource.</summary>
    public IOauthClient Oauth { get; }

    /// <summary>Constructed by <c>AddHubSpot</c>; resolve via dependency injection rather than calling this directly.</summary>
    public HubSpotClient(
        NotesFacade notes,
        ContactsFacade contacts,
        CompaniesFacade companies,
        DealsFacade deals,
        AssociationsFacade associations,
        TicketsFacade tickets,
        ProductsFacade products,
        LineItemsFacade lineItems,
        QuotesFacade quotes,
        CallsFacade calls,
        EmailsFacade emails,
        MeetingsFacade meetings,
        TasksFacade tasks,
        ICrmOwnersClient owners,
        IPropertiesClient properties,
        IOauthClient oauth)
    {
        Crm = new CrmFacade(
            notes, contacts, companies, deals, associations,
            tickets, products, lineItems, quotes, calls, emails, meetings, tasks,
            owners, properties);
        Oauth = oauth;
    }
}
