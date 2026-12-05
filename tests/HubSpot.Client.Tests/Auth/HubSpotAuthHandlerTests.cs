using System.Net;
using HubSpot.Client.Auth;
using HubSpot.Client.Tests.TestInfrastructure;

namespace HubSpot.Client.Tests.Auth;

public class HubSpotAuthHandlerTests
{
    [Fact]
    public async Task SendAsync_SetsBearerAuthorizationHeaderFromTokenProvider()
    {
        var inner = new FakeHttpMessageHandler(HttpStatusCode.OK);
        var handler = new HubSpotAuthHandler(new StaticTokenProvider("abc123")) { InnerHandler = inner };
        using var invoker = new HttpMessageInvoker(handler);

        await invoker.SendAsync(new HttpRequestMessage(HttpMethod.Get, "https://api.hubapi.com/x"), CancellationToken.None);

        Assert.NotNull(inner.LastRequest);
        Assert.Equal("Bearer", inner.LastRequest!.Headers.Authorization?.Scheme);
        Assert.Equal("abc123", inner.LastRequest.Headers.Authorization?.Parameter);
    }
}
