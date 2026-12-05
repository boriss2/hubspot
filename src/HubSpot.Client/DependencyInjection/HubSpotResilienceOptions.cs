using Microsoft.Extensions.Http.Resilience;

namespace HubSpot.Client.DependencyInjection;

/// <summary>
/// The resilience configuration applied to every typed HubSpot client registered by
/// <see cref="ServiceCollectionExtensions.AddHubSpot"/> — the standard handler's
/// retry/circuit-breaker/timeout defaults, customized to honor a <c>429</c>
/// response's <c>Retry-After</c> header instead of the default backoff calculation.
/// Extracted into its own named method (rather than a local function inside
/// <c>AddHubSpot</c>) so it can be exercised directly in tests against a fake
/// handler, without duplicating the configuration and risking test/production drift.
/// </summary>
public static class HubSpotResilienceOptions
{
    /// <summary>Applies the Retry-After customization to <paramref name="resilience"/>.</summary>
    public static void Configure(HttpStandardResilienceOptions resilience)
    {
        resilience.Retry.DelayGenerator = args =>
        {
            var retryAfter = args.Outcome.Result?.Headers.RetryAfter?.Delta;
            return ValueTask.FromResult(retryAfter);
        };
    }
}
