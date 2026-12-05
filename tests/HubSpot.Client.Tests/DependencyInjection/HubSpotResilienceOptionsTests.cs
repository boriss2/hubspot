using System.Diagnostics;
using System.Net;
using System.Net.Http.Headers;
using HubSpot.Client.DependencyInjection;
using HubSpot.Client.Tests.TestInfrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace HubSpot.Client.Tests.DependencyInjection;

public class HubSpotResilienceOptionsTests
{
    [Fact]
    public async Task Configure_RetriesOn429AndHonorsRetryAfterDelay()
    {
        var fakeHandler = new FakeHttpMessageHandler(_ =>
        {
            var response = new HttpResponseMessage(HttpStatusCode.TooManyRequests);
            response.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromMilliseconds(50));
            return response;
        });

        var services = new ServiceCollection();
        services.AddHttpClient("test")
            .ConfigurePrimaryHttpMessageHandler(() => fakeHandler)
            .AddStandardResilienceHandler(resilience =>
            {
                resilience.Retry.MaxRetryAttempts = 2;
                HubSpotResilienceOptions.Configure(resilience);
            });

        using var provider = services.BuildServiceProvider();
        var client = provider.GetRequiredService<IHttpClientFactory>().CreateClient("test");

        var stopwatch = Stopwatch.StartNew();
        var response = await client.GetAsync("https://example.invalid/test");
        stopwatch.Stop();

        // 1 initial attempt + 2 retries.
        Assert.Equal(3, fakeHandler.CallCount);
        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);

        // Each retry should wait ~50ms (the Retry-After value), not the standard
        // handler's default exponential backoff (which starts in the seconds range
        // with jitter) — this is the regression this test guards against.
        Assert.InRange(stopwatch.ElapsedMilliseconds, 90, 2000);
    }

    [Fact]
    public async Task Configure_FallsBackToDefaultDelay_WhenNoRetryAfterHeader()
    {
        var fakeHandler = new FakeHttpMessageHandler(HttpStatusCode.TooManyRequests);

        var services = new ServiceCollection();
        services.AddHttpClient("test")
            .ConfigurePrimaryHttpMessageHandler(() => fakeHandler)
            .AddStandardResilienceHandler(resilience =>
            {
                resilience.Retry.MaxRetryAttempts = 1;
                HubSpotResilienceOptions.Configure(resilience);
            });

        using var provider = services.BuildServiceProvider();
        var client = provider.GetRequiredService<IHttpClientFactory>().CreateClient("test");

        var response = await client.GetAsync("https://example.invalid/test");

        // No Retry-After header present — DelayGenerator must return null (falling
        // back to the standard handler's own backoff) rather than throwing or
        // retrying with a zero delay.
        Assert.Equal(2, fakeHandler.CallCount);
        Assert.Equal(HttpStatusCode.TooManyRequests, response.StatusCode);
    }
}
