using HubSpot.Client.Auth;

namespace HubSpot.Client.DependencyInjection;

/// <summary>Configuration for <see cref="ServiceCollectionExtensions.AddHubSpot"/>.</summary>
public sealed class HubSpotOptions
{
    /// <summary>A HubSpot private-app access token. Ignored if <see cref="TokenProvider"/> is set.</summary>
    public string? AccessToken { get; set; }

    /// <summary>
    /// A custom token provider (e.g. <see cref="OAuthTokenProvider"/>). Takes
    /// precedence over <see cref="AccessToken"/> when set.
    /// </summary>
    public ITokenProvider? TokenProvider { get; set; }

    /// <summary>The HubSpot API base address. Defaults to the public API.</summary>
    public Uri BaseUrl { get; set; } = new("https://api.hubapi.com");
}
