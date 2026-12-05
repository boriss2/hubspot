namespace HubSpot.Client.Auth;

/// <summary>
/// A token provider for HubSpot private-app access tokens, which do not expire or
/// refresh.
/// </summary>
public sealed class StaticTokenProvider : ITokenProvider
{
    private readonly string _accessToken;

    /// <summary>Creates a provider that always returns <paramref name="accessToken"/>.</summary>
    public StaticTokenProvider(string accessToken)
    {
        _accessToken = accessToken;
    }

    /// <inheritdoc/>
    public Task<string> GetAccessTokenAsync(CancellationToken cancellationToken) =>
        Task.FromResult(_accessToken);
}
