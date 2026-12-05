using HubSpot.Auth.Oauth;

namespace HubSpot.Client.Auth;

/// <summary>
/// A token provider for HubSpot OAuth apps. Caches the current access token and
/// transparently refreshes it via <see cref="IOauthClient"/> once it is within
/// <see cref="ClockSkewBuffer"/> of expiring. Concurrent callers during an
/// in-flight refresh all await the same refresh instead of triggering their own.
/// </summary>
public sealed class OAuthTokenProvider : ITokenProvider
{
    private static readonly TimeSpan ClockSkewBuffer = TimeSpan.FromSeconds(60);

    private readonly IOauthClient _oauthClient;
    private readonly string _clientId;
    private readonly string _clientSecret;
    private readonly TimeProvider _timeProvider;
    private readonly SemaphoreSlim _refreshLock = new(1, 1);

    private string _accessToken;
    private string _refreshToken;
    private DateTimeOffset _expiresAt;

    /// <summary>Creates a provider seeded with an already-issued access/refresh token pair.</summary>
    public OAuthTokenProvider(
        IOauthClient oauthClient,
        string clientId,
        string clientSecret,
        string accessToken,
        string refreshToken,
        DateTimeOffset expiresAt,
        TimeProvider? timeProvider = null)
    {
        _oauthClient = oauthClient;
        _clientId = clientId;
        _clientSecret = clientSecret;
        _accessToken = accessToken;
        _refreshToken = refreshToken;
        _expiresAt = expiresAt;
        _timeProvider = timeProvider ?? TimeProvider.System;
    }

    /// <inheritdoc/>
    public async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
    {
        if (_timeProvider.GetUtcNow() + ClockSkewBuffer < _expiresAt)
            return _accessToken;

        await _refreshLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (_timeProvider.GetUtcNow() + ClockSkewBuffer < _expiresAt)
                return _accessToken;

            var body = new Body
            {
                Grant_type = BodyGrant_type.Refresh_token,
                Client_id = _clientId,
                Client_secret = _clientSecret,
                Refresh_token = _refreshToken,
            };
            AccessTokenResponse response;
            try
            {
                response = await _oauthClient
                    .Post_oauth_202603_token__oauth_v3_tokenAsync(body, cancellationToken)
                    .ConfigureAwait(false);
            }
            catch (ApiException ex)
            {
                // Runs underneath every typed client call via HubSpotAuthHandler, so a
                // refresh failure here must surface as the same exception type callers
                // are told to expect from any HubSpot.Client call, not this group's own
                // HubSpot.Auth.Oauth.ApiException.
                throw new HubSpotException(ex.Message, ex.StatusCode, ex.Response, ex);
            }

            _accessToken = response.Access_token;
            _refreshToken = response.Refresh_token;
            _expiresAt = _timeProvider.GetUtcNow() + TimeSpan.FromSeconds(response.Expires_in);
            return _accessToken;
        }
        finally
        {
            _refreshLock.Release();
        }
    }
}
