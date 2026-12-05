using HubSpot.CRM.CrmOwners;
using HubSpot.CRM.Properties;

namespace HubSpot.Client;

/// <summary>
/// CRM object access. <see cref="Notes"/>/<see cref="Contacts"/>/<see cref="Companies"/>/
/// <see cref="Deals"/>/<see cref="Associations"/> are "thick" wrappers adding cursor
/// paging and <see cref="HubSpotException"/> translation; <see cref="Owners"/> and
/// <see cref="Properties"/> are thin pass-throughs to the generated client, since
/// Properties has no pagination and Owners' one paginated method doesn't warrant a
/// bespoke wrapper.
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

    /// <summary>Owner access (thin pass-through — no bespoke wrapper needed).</summary>
    public ICrmOwnersClient Owners { get; }

    /// <summary>Property definition access (thin pass-through — not paginated).</summary>
    public IPropertiesClient Properties { get; }

    internal CrmFacade(
        NotesFacade notes,
        ContactsFacade contacts,
        CompaniesFacade companies,
        DealsFacade deals,
        AssociationsFacade associations,
        ICrmOwnersClient owners,
        IPropertiesClient properties)
    {
        Notes = notes;
        Contacts = contacts;
        Companies = companies;
        Deals = deals;
        Associations = associations;
        Owners = owners;
        Properties = properties;
    }
}
