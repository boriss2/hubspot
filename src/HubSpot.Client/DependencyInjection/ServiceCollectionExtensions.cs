using HubSpot.Auth.Oauth;
using HubSpot.Client.Auth;
using HubSpot.CRM.Associations;
using HubSpot.CRM.Companies;
using HubSpot.CRM.Contacts;
using HubSpot.CRM.CrmOwners;
using HubSpot.CRM.Deals;
using HubSpot.CRM.Notes;
using HubSpot.CRM.Properties;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Polly.Retry;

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

        void ConfigureResilience(HttpStandardResilienceOptions resilience)
        {
            resilience.Retry.DelayGenerator = args =>
            {
                var retryAfter = args.Outcome.Result?.Headers.RetryAfter?.Delta;
                return ValueTask.FromResult(retryAfter);
            };
        }

        void AddTypedClient<TInterface, TImplementation>()
            where TInterface : class
            where TImplementation : class, TInterface
        {
            services.AddHttpClient<TInterface, TImplementation>(client => client.BaseAddress = options.BaseUrl)
                .AddHttpMessageHandler<HubSpotAuthHandler>()
                .AddStandardResilienceHandler(ConfigureResilience);
        }

        AddTypedClient<INotesClient, NotesClient>();
        AddTypedClient<IContactsClient, ContactsClient>();
        AddTypedClient<ICompaniesClient, CompaniesClient>();
        AddTypedClient<IDealsClient, DealsClient>();
        AddTypedClient<IAssociationsClient, AssociationsClient>();
        AddTypedClient<ICrmOwnersClient, CrmOwnersClient>();
        AddTypedClient<IPropertiesClient, PropertiesClient>();
        AddTypedClient<IOauthClient, OauthClient>();

        services.AddSingleton(sp => new Client.NotesFacade(sp.GetRequiredService<INotesClient>()));
        services.AddSingleton(sp => new Client.ContactsFacade(sp.GetRequiredService<IContactsClient>()));
        services.AddSingleton(sp => new Client.CompaniesFacade(sp.GetRequiredService<ICompaniesClient>()));
        services.AddSingleton(sp => new Client.DealsFacade(sp.GetRequiredService<IDealsClient>()));
        services.AddSingleton(sp => new Client.AssociationsFacade(sp.GetRequiredService<IAssociationsClient>()));
        services.AddSingleton<Client.HubSpotClient>();

        return services;
    }
}
