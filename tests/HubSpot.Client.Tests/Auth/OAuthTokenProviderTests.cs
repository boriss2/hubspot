using HubSpot.Auth.Oauth;
using HubSpot.Client.Auth;
using HubSpot.Client.Tests.TestInfrastructure;

namespace HubSpot.Client.Tests.Auth;

public class OAuthTokenProviderTests
{
    [Fact]
    public async Task GetAccessTokenAsync_ReturnsCachedToken_WhenNotExpired()
    {
        var time = new FakeTimeProvider(DateTimeOffset.UtcNow);
        var oauthClient = new FakeOauthClient(_ => throw new InvalidOperationException("should not refresh"));
        var provider = new OAuthTokenProvider(
            oauthClient, "client-id", "client-secret", "access-1", "refresh-1",
            time.GetUtcNow() + TimeSpan.FromMinutes(30), time);

        var token = await provider.GetAccessTokenAsync(CancellationToken.None);

        Assert.Equal("access-1", token);
        Assert.Equal(0, oauthClient.RefreshCallCount);
    }

    [Fact]
    public async Task GetAccessTokenAsync_Refreshes_WhenExpired()
    {
        var time = new FakeTimeProvider(DateTimeOffset.UtcNow);
        var oauthClient = new FakeOauthClient(_ => new AccessTokenResponse
        {
            Access_token = "access-2",
            Refresh_token = "refresh-2",
            Expires_in = 1800,
        });
        var provider = new OAuthTokenProvider(
            oauthClient, "client-id", "client-secret", "access-1", "refresh-1",
            time.GetUtcNow() + TimeSpan.FromSeconds(1), time);

        time.Advance(TimeSpan.FromSeconds(2));
        var token = await provider.GetAccessTokenAsync(CancellationToken.None);

        Assert.Equal("access-2", token);
        Assert.Equal(1, oauthClient.RefreshCallCount);

        var cached = await provider.GetAccessTokenAsync(CancellationToken.None);
        Assert.Equal("access-2", cached);
        Assert.Equal(1, oauthClient.RefreshCallCount);
    }

    [Fact]
    public async Task GetAccessTokenAsync_ConcurrentCallsDuringRefresh_OnlyRefreshOnce()
    {
        var time = new FakeTimeProvider(DateTimeOffset.UtcNow);
        var refreshStarted = new SemaphoreSlim(0);
        var releaseRefresh = new SemaphoreSlim(0);
        var oauthClient = new FakeOauthClient(_ =>
        {
            refreshStarted.Release();
            releaseRefresh.Wait();
            return new AccessTokenResponse { Access_token = "access-2", Refresh_token = "refresh-2", Expires_in = 1800 };
        });
        var provider = new OAuthTokenProvider(
            oauthClient, "client-id", "client-secret", "access-1", "refresh-1",
            time.GetUtcNow() - TimeSpan.FromSeconds(1), time);

        var call1 = provider.GetAccessTokenAsync(CancellationToken.None);
        await refreshStarted.WaitAsync();
        var call2 = provider.GetAccessTokenAsync(CancellationToken.None);
        releaseRefresh.Release();

        var results = await Task.WhenAll(call1, call2);

        Assert.All(results, token => Assert.Equal("access-2", token));
        Assert.Equal(1, oauthClient.RefreshCallCount);
    }

    [Fact]
    public async Task GetAccessTokenAsync_RefreshFails_ThrowsHubSpotExceptionNotRawApiException()
    {
        var time = new FakeTimeProvider(DateTimeOffset.UtcNow);
        var oauthClient = new FakeOauthClient(_ => throw new ApiException(
            "invalid_grant", 400, "{\"message\":\"invalid_grant\"}",
            new Dictionary<string, IEnumerable<string>>(), null));
        var provider = new OAuthTokenProvider(
            oauthClient, "client-id", "client-secret", "access-1", "refresh-1",
            time.GetUtcNow() - TimeSpan.FromSeconds(1), time);

        var ex = await Assert.ThrowsAsync<HubSpotException>(
            () => provider.GetAccessTokenAsync(CancellationToken.None));

        Assert.Equal(400, ex.StatusCode);
    }
}
