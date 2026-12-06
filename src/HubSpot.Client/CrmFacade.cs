using HubSpot.CRM.CrmOwners;
using HubSpot.CRM.Pipelines;
using HubSpot.CRM.Properties;
using HubSpot.CRM.Schemas;

namespace HubSpot.Client;

/// <summary>
/// CRM object access. <see cref="Notes"/>/<see cref="Contacts"/>/<see cref="Companies"/>/
/// <see cref="Deals"/>/<see cref="Associations"/>/<see cref="Tickets"/>/<see cref="Products"/>/
/// <see cref="LineItems"/>/<see cref="Quotes"/>/<see cref="Calls"/>/<see cref="Emails"/>/
/// <see cref="Meetings"/>/<see cref="Tasks"/>/<see cref="Leads"/>/<see cref="Records"/> are
/// "thick" wrappers adding cursor paging and <see cref="HubSpotException"/> translation —
/// <see cref="Records"/> is the odd one out: it's generic over <c>objectType</c> at call
/// time (not a fixed type baked into the endpoint), so it's how you work with custom
/// object records, which have no dedicated generated client of their own.
/// <see cref="Owners"/>, <see cref="Properties"/>, <see cref="Pipelines"/>, and
/// <see cref="Schemas"/> are thin pass-throughs to the generated client — none of the
/// four are cursor-paginated.
/// </summary>
public sealed class CrmFacade
{
    /// <summary>Note access with cursor paging.</summary>
    public NotesFacade Notes { get; }

    /// <summary>Contact access with cursor paging.</summary>
    public ContactsFacade Contacts { get; }

    /// <summary>Company access with cursor paging.</summary>
    public CompaniesFacade Companies { get; }

    /// <summary>Deal access with cursor paging.</summary>
    public DealsFacade Deals { get; }

    /// <summary>Association access with cursor paging.</summary>
    public AssociationsFacade Associations { get; }

    /// <summary>Ticket access with cursor paging.</summary>
    public TicketsFacade Tickets { get; }

    /// <summary>Product access with cursor paging.</summary>
    public ProductsFacade Products { get; }

    /// <summary>Line item access with cursor paging.</summary>
    public LineItemsFacade LineItems { get; }

    /// <summary>Quote access with cursor paging.</summary>
    public QuotesFacade Quotes { get; }

    /// <summary>Call engagement access with cursor paging.</summary>
    public CallsFacade Calls { get; }

    /// <summary>Email engagement access with cursor paging.</summary>
    public EmailsFacade Emails { get; }

    /// <summary>Meeting engagement access with cursor paging.</summary>
    public MeetingsFacade Meetings { get; }

    /// <summary>Task access with cursor paging.</summary>
    public TasksFacade Tasks { get; }

    /// <summary>Lead access with cursor paging.</summary>
    public LeadsFacade Leads { get; }

    /// <summary>Generic record access for any object type (including custom objects), with cursor paging.</summary>
    public RecordsFacade Records { get; }

    /// <summary>Owner access (thin pass-through — no bespoke wrapper needed).</summary>
    public ICrmOwnersClient Owners { get; }

    /// <summary>Property definition access (thin pass-through — not paginated).</summary>
    public IPropertiesClient Properties { get; }

    /// <summary>Pipeline access, scoped per object type (thin pass-through — not paginated).</summary>
    public IPipelinesClient Pipelines { get; }

    /// <summary>Custom object schema (type definition) access (thin pass-through — not paginated).</summary>
    public ISchemasClient Schemas { get; }

    internal CrmFacade(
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
        LeadsFacade leads,
        RecordsFacade records,
        ICrmOwnersClient owners,
        IPropertiesClient properties,
        IPipelinesClient pipelines,
        ISchemasClient schemas)
    {
        Notes = notes;
        Contacts = contacts;
        Companies = companies;
        Deals = deals;
        Associations = associations;
        Tickets = tickets;
        Products = products;
        LineItems = lineItems;
        Quotes = quotes;
        Calls = calls;
        Emails = emails;
        Meetings = meetings;
        Tasks = tasks;
        Leads = leads;
        Records = records;
        Owners = owners;
        Properties = properties;
        Pipelines = pipelines;
        Schemas = schemas;
    }
}
