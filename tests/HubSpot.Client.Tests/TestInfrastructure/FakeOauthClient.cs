using HubSpot.Auth.Oauth;

namespace HubSpot.Client.Tests.TestInfrastructure;

/// <summary>A minimal <see cref="IOauthClient"/> fake for testing <see cref="HubSpot.Client.Auth.OAuthTokenProvider"/>.</summary>
public sealed class FakeOauthClient : IOauthClient
{
    private readonly Func<Body?, AccessTokenResponse> _onRefresh;

    public int RefreshCallCount { get; private set; }

    public FakeOauthClient(Func<Body?, AccessTokenResponse> onRefresh)
    {
        _onRefresh = onRefresh;
    }

    public Task<AccessTokenResponse> Post_oauth_202603_token__oauth_v3_tokenAsync(Body? body) =>
        Post_oauth_202603_token__oauth_v3_tokenAsync(body, CancellationToken.None);

    public Task<AccessTokenResponse> Post_oauth_202603_token__oauth_v3_tokenAsync(
        Body? body, CancellationToken cancellationToken)
    {
        RefreshCallCount++;
        // Runs on a background thread so tests exercising concurrent callers get a
        // real asynchronous suspension point here instead of blocking inline.
        return Task.Run(() => _onRefresh(body), cancellationToken);
    }

    public Task<PublicAccessTokenInfoResponse> Post_oauth_202603_token_introspect__oauth_v3_token_introspectAsync(Body2? body) =>
        throw new NotImplementedException();

    public Task<PublicAccessTokenInfoResponse> Post_oauth_202603_token_introspect__oauth_v3_token_introspectAsync(
        Body2? body, CancellationToken cancellationToken) =>
        throw new NotImplementedException();

    public Task Post_oauth_202603_token_revoke__oauth_v3_token_revokeAsync(Body3? body) =>
        throw new NotImplementedException();

    public Task Post_oauth_202603_token_revoke__oauth_v3_token_revokeAsync(
        Body3? body, CancellationToken cancellationToken) =>
        throw new NotImplementedException();
}
