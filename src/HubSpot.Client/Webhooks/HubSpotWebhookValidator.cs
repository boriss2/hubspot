using System.Security.Cryptography;
using System.Text;

namespace HubSpot.Client.Webhooks;

/// <summary>
/// Validates HubSpot's v3 webhook request signature: an HMAC-SHA256 digest of
/// <c>method + uri + body + timestamp</c>, keyed by the app's client secret, sent
/// as the base64-encoded <c>X-HubSpot-Signature-v3</c> header alongside a
/// millisecond-epoch <c>X-HubSpot-Request-Timestamp</c> header.
/// </summary>
public static class HubSpotWebhookValidator
{
    private static readonly TimeSpan MaxRequestAge = TimeSpan.FromMinutes(5);

    /// <summary>
    /// Returns <c>true</c> only if <paramref name="signatureHeader"/> matches the
    /// expected HMAC for the given request, and <paramref name="timestampHeader"/>
    /// is no more than 5 minutes old relative to <paramref name="timeProvider"/>.
    /// </summary>
    public static bool IsValid(
        string clientSecret,
        string httpMethod,
        string requestUri,
        string requestBody,
        string signatureHeader,
        string timestampHeader,
        TimeProvider? timeProvider = null)
    {
        // clientSecret is app configuration, not request input — a missing secret is a
        // deployment misconfiguration that should fail loudly, not be silently treated
        // as "reject all requests" (which would look identical to a working validator
        // under attack) or, worse, used as-is to compute a publicly-guessable HMAC.
        if (string.IsNullOrEmpty(clientSecret))
            throw new ArgumentException("Client secret must not be null or empty.", nameof(clientSecret));

        // signatureHeader/timestampHeader come from the incoming (untrusted) request and
        // may be absent entirely — treat that the same as any other malformed input.
        if (string.IsNullOrEmpty(signatureHeader) || string.IsNullOrEmpty(timestampHeader))
            return false;

        if (!long.TryParse(timestampHeader, out var timestampMs))
            return false;

        DateTimeOffset requestTime;
        try
        {
            requestTime = DateTimeOffset.FromUnixTimeMilliseconds(timestampMs);
        }
        catch (ArgumentOutOfRangeException)
        {
            // timestampHeader parsed as a long but is outside the representable
            // DateTimeOffset range (e.g. a crafted/attacker-controlled header) —
            // treat it the same as any other malformed timestamp.
            return false;
        }

        var now = (timeProvider ?? TimeProvider.System).GetUtcNow();
        if (now - requestTime > MaxRequestAge)
            return false;

        var toSign = httpMethod + requestUri + requestBody + timestampHeader;
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(clientSecret));
        var expectedSignature = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(toSign)));

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expectedSignature),
            Encoding.UTF8.GetBytes(signatureHeader));
    }
}
