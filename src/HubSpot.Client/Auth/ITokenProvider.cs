namespace HubSpot.Client.Auth;

/// <summary>
/// Supplies the bearer token to use for a HubSpot API request. Implementations may
/// return a fixed token (private-app auth) or fetch/refresh one on demand (OAuth).
/// </summary>
public interface ITokenProvider
{
    /// <summary>Returns a currently-valid access token.</summary>
    Task<string> GetAccessTokenAsync(CancellationToken cancellationToken);
}
