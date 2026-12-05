using HubSpot.Auth.Oauth;

namespace HubSpot.Client.Auth;

/// <summary>
/// A token provider for HubSpot OAuth apps. Caches the current access token and
/// transparently refreshes it via <see cref="IOauthClient"/> once it is within
/// <see cref="ClockSkewBuffer"/> of expiring. Concurrent callers during an
/// in-flight refresh all await the same refresh instead of triggering their own.
/// </summary>
public sealed class OAuthTokenProvider : ITokenProvider, IDisposable
{
    private static readonly TimeSpan ClockSkewBuffer = TimeSpan.FromSeconds(60);

    private readonly IOauthClient _oauthClient;
    private readonly string _clientId;
    private readonly string _clientSecret;
    private readonly TimeProvider _timeProvider;
    private readonly SemaphoreSlim _refreshLock = new(1, 1);

    // The access/refresh token and their expiry are read on the fast path without
    // holding _refreshLock, so they're bundled into one immutable snapshot and
    // swapped via a single Volatile reference read/write rather than three
    // separate field reads/writes — a reader always sees either the fully-old or
    // fully-new state, never a torn mix of old-token/new-expiry.
    private TokenState _state;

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
        _timeProvider = timeProvider ?? TimeProvider.System;
        _state = new TokenState(accessToken, refreshToken, expiresAt);
    }

    /// <inheritdoc/>
    public async Task<string> GetAccessTokenAsync(CancellationToken cancellationToken)
    {
        var state = Volatile.Read(ref _state);
        if (_timeProvider.GetUtcNow() + ClockSkewBuffer < state.ExpiresAt)
            return state.AccessToken;

        await _refreshLock.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            state = Volatile.Read(ref _state);
            if (_timeProvider.GetUtcNow() + ClockSkewBuffer < state.ExpiresAt)
                return state.AccessToken;

            var body = new Body
            {
                Grant_type = BodyGrant_type.Refresh_token,
                Client_id = _clientId,
                Client_secret = _clientSecret,
                Refresh_token = state.RefreshToken,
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

            var newState = new TokenState(
                response.Access_token,
                response.Refresh_token,
                _timeProvider.GetUtcNow() + TimeSpan.FromSeconds(response.Expires_in));
            Volatile.Write(ref _state, newState);
            return newState.AccessToken;
        }
        finally
        {
            _refreshLock.Release();
        }
    }

    /// <inheritdoc/>
    public void Dispose() => _refreshLock.Dispose();

    private sealed record TokenState(string AccessToken, string RefreshToken, DateTimeOffset ExpiresAt);
}
