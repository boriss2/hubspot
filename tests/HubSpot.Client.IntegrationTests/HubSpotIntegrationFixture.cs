using HubSpot.Client.DependencyInjection;
using Microsoft.Extensions.DependencyInjection;

namespace HubSpot.Client.IntegrationTests;

/// <summary>
/// Builds a real <see cref="HubSpotClient"/> wired against the live HubSpot API,
/// authorized with a token from the <c>HUBSPOT_TOKEN</c> environment variable.
/// Every test using this fixture must call <see cref="SkipIfNoToken"/> first so the
/// suite degrades to "skipped" rather than "failed" when no token is configured —
/// these tests make real network calls against a HubSpot account and are never run
/// as part of the default build/CI path.
/// </summary>
public sealed class HubSpotIntegrationFixture : IDisposable
{
    private readonly ServiceProvider? _provider;

    public bool HasToken { get; }
    public HubSpotClient? Client { get; }

    /// <summary>Resolves a service, e.g. a generated client for seeding records the facade cannot create.</summary>
    public T GetService<T>() where T : notnull => _provider!.GetRequiredService<T>();

    public HubSpotIntegrationFixture()
    {
        var token = Environment.GetEnvironmentVariable("HUBSPOT_TOKEN");
        HasToken = !string.IsNullOrEmpty(token);
        if (!HasToken)
            return;

        var services = new ServiceCollection();
        services.AddHubSpot(options => options.AccessToken = token);
        _provider = services.BuildServiceProvider();
        Client = _provider.GetRequiredService<HubSpotClient>();
    }

    public void SkipIfNoToken() =>
        Skip.IfNot(HasToken, "Set HUBSPOT_TOKEN to a HubSpot private-app token to run integration tests.");

    public void Dispose() => _provider?.Dispose();
}
