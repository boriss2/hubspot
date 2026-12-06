using HubSpot.Auth.Oauth;
using HubSpot.Client.Auth;
using HubSpot.CRM.Associations;
using HubSpot.CRM.Calls;
using HubSpot.CRM.Companies;
using HubSpot.CRM.Contacts;
using HubSpot.CRM.CrmOwners;
using HubSpot.CRM.CustomObjects;
using HubSpot.CRM.Deals;
using HubSpot.CRM.Emails;
using HubSpot.CRM.Leads;
using HubSpot.CRM.LineItems;
using HubSpot.CRM.Meetings;
using HubSpot.CRM.Notes;
using HubSpot.CRM.Pipelines;
using HubSpot.CRM.Products;
using HubSpot.CRM.Properties;
using HubSpot.CRM.Quotes;
using HubSpot.CRM.Schemas;
using HubSpot.CRM.Tasks;
using HubSpot.CRM.Tickets;
using Microsoft.Extensions.DependencyInjection;

namespace HubSpot.Client.DependencyInjection;

/// <summary>Registers a <see cref="Client.HubSpotClient"/> and its underlying typed HTTP clients.</summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers all generated HubSpot API clients as typed <see cref="HttpClient"/>s
    /// (authorized via <see cref="HubSpotAuthHandler"/>, resilient via the standard
    /// resilience handler with <c>Retry-After</c> honored), plus the
    /// <see cref="Client.HubSpotClient"/> facade that wraps them.
    /// </summary>
    public static IServiceCollection AddHubSpot(this IServiceCollection services, Action<HubSpotOptions> configure)
    {
        var options = new HubSpotOptions();
        configure(options);

        if (options.TokenProvider is null && string.IsNullOrEmpty(options.AccessToken))
            throw new InvalidOperationException(
                $"{nameof(HubSpotOptions)}.{nameof(HubSpotOptions.AccessToken)} or " +
                $"{nameof(HubSpotOptions.TokenProvider)} must be set.");

        services.AddSingleton(options);
        services.AddSingleton<ITokenProvider>(
            options.TokenProvider ?? new StaticTokenProvider(options.AccessToken!));
        services.AddTransient<HubSpotAuthHandler>();

        void AddTypedClient<TInterface, TImplementation>()
            where TInterface : class
            where TImplementation : class, TInterface
        {
            services.AddHttpClient<TInterface, TImplementation>(client => client.BaseAddress = options.BaseUrl)
                .AddHttpMessageHandler<HubSpotAuthHandler>()
                .AddStandardResilienceHandler(HubSpotResilienceOptions.Configure);
        }

        AddTypedClient<INotesClient, NotesClient>();
        AddTypedClient<IContactsClient, ContactsClient>();
        AddTypedClient<ICompaniesClient, CompaniesClient>();
        AddTypedClient<IDealsClient, DealsClient>();
        AddTypedClient<IAssociationsClient, AssociationsClient>();
        AddTypedClient<ITicketsClient, TicketsClient>();
        AddTypedClient<IProductsClient, ProductsClient>();
        AddTypedClient<ILineItemsClient, LineItemsClient>();
        AddTypedClient<IQuotesClient, QuotesClient>();
        AddTypedClient<ICallsClient, CallsClient>();
        AddTypedClient<IEmailsClient, EmailsClient>();
        AddTypedClient<IMeetingsClient, MeetingsClient>();
        AddTypedClient<ITasksClient, TasksClient>();
        AddTypedClient<ILeadsClient, LeadsClient>();
        AddTypedClient<ICustomObjectsClient, CustomObjectsClient>();
        AddTypedClient<ICrmOwnersClient, CrmOwnersClient>();
        AddTypedClient<IPropertiesClient, PropertiesClient>();
        AddTypedClient<IPipelinesClient, PipelinesClient>();
        AddTypedClient<ISchemasClient, SchemasClient>();
        AddTypedClient<IOauthClient, OauthClient>();

        services.AddSingleton(sp => new Client.NotesFacade(sp.GetRequiredService<INotesClient>()));
        services.AddSingleton(sp => new Client.ContactsFacade(sp.GetRequiredService<IContactsClient>()));
        services.AddSingleton(sp => new Client.CompaniesFacade(sp.GetRequiredService<ICompaniesClient>()));
        services.AddSingleton(sp => new Client.DealsFacade(sp.GetRequiredService<IDealsClient>()));
        services.AddSingleton(sp => new Client.AssociationsFacade(sp.GetRequiredService<IAssociationsClient>()));
        services.AddSingleton(sp => new Client.TicketsFacade(sp.GetRequiredService<ITicketsClient>()));
        services.AddSingleton(sp => new Client.ProductsFacade(sp.GetRequiredService<IProductsClient>()));
        services.AddSingleton(sp => new Client.LineItemsFacade(sp.GetRequiredService<ILineItemsClient>()));
        services.AddSingleton(sp => new Client.QuotesFacade(sp.GetRequiredService<IQuotesClient>()));
        services.AddSingleton(sp => new Client.CallsFacade(sp.GetRequiredService<ICallsClient>()));
        services.AddSingleton(sp => new Client.EmailsFacade(sp.GetRequiredService<IEmailsClient>()));
        services.AddSingleton(sp => new Client.MeetingsFacade(sp.GetRequiredService<IMeetingsClient>()));
        services.AddSingleton(sp => new Client.TasksFacade(sp.GetRequiredService<ITasksClient>()));
        services.AddSingleton(sp => new Client.LeadsFacade(sp.GetRequiredService<ILeadsClient>()));
        services.AddSingleton(sp => new Client.RecordsFacade(sp.GetRequiredService<ICustomObjectsClient>()));
        services.AddSingleton<Client.HubSpotClient>();

        return services;
    }
}
