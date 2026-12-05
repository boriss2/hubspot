using HubSpot.Client.Auth;

namespace HubSpot.Client.Tests.Auth;

public class StaticTokenProviderTests
{
    [Fact]
    public async Task GetAccessTokenAsync_AlwaysReturnsTheSameToken()
    {
        var provider = new StaticTokenProvider("fixed-token");

        var first = await provider.GetAccessTokenAsync(CancellationToken.None);
        var second = await provider.GetAccessTokenAsync(CancellationToken.None);

        Assert.Equal("fixed-token", first);
        Assert.Equal("fixed-token", second);
    }
}
