using System.Security.Cryptography;
using System.Text;
using HubSpot.Client.Tests.TestInfrastructure;
using HubSpot.Client.Webhooks;

namespace HubSpot.Client.Tests.Webhooks;

public class HubSpotWebhookValidatorTests
{
    private const string ClientSecret = "test-client-secret";
    private const string Method = "POST";
    private const string Uri = "https://example.com/webhook";
    private const string Body = "{\"event\":\"contact.creation\"}";

    private static (string Signature, string Timestamp) Sign(
        string clientSecret, string method, string uri, string body, DateTimeOffset timestamp)
    {
        var timestampHeader = timestamp.ToUnixTimeMilliseconds().ToString();
        var toSign = method + uri + body + timestampHeader;
        using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(clientSecret));
        var signature = Convert.ToBase64String(hmac.ComputeHash(Encoding.UTF8.GetBytes(toSign)));
        return (signature, timestampHeader);
    }

    [Fact]
    public void IsValid_CorrectSignatureWithinWindow_ReturnsTrue()
    {
        var time = new FakeTimeProvider(DateTimeOffset.UtcNow);
        var (signature, timestamp) = Sign(ClientSecret, Method, Uri, Body, time.GetUtcNow());

        Assert.True(HubSpotWebhookValidator.IsValid(ClientSecret, Method, Uri, Body, signature, timestamp, time));
    }

    [Fact]
    public void IsValid_TamperedBody_ReturnsFalse()
    {
        var time = new FakeTimeProvider(DateTimeOffset.UtcNow);
        var (signature, timestamp) = Sign(ClientSecret, Method, Uri, Body, time.GetUtcNow());

        Assert.False(HubSpotWebhookValidator.IsValid(
            ClientSecret, Method, Uri, Body + "tampered", signature, timestamp, time));
    }

    [Fact]
    public void IsValid_TamperedSignature_ReturnsFalse()
    {
        var time = new FakeTimeProvider(DateTimeOffset.UtcNow);
        var (_, timestamp) = Sign(ClientSecret, Method, Uri, Body, time.GetUtcNow());

        Assert.False(HubSpotWebhookValidator.IsValid(
            ClientSecret, Method, Uri, Body, "not-a-real-signature", timestamp, time));
    }

    [Fact]
    public void IsValid_TimestampJustInsideFiveMinutes_ReturnsTrue()
    {
        var requestTime = DateTimeOffset.UtcNow;
        var time = new FakeTimeProvider(requestTime + TimeSpan.FromMinutes(5) - TimeSpan.FromSeconds(1));
        var (signature, timestamp) = Sign(ClientSecret, Method, Uri, Body, requestTime);

        Assert.True(HubSpotWebhookValidator.IsValid(ClientSecret, Method, Uri, Body, signature, timestamp, time));
    }

    [Fact]
    public void IsValid_TimestampJustPastFiveMinutes_ReturnsFalse()
    {
        var requestTime = DateTimeOffset.UtcNow;
        var time = new FakeTimeProvider(requestTime + TimeSpan.FromMinutes(5) + TimeSpan.FromSeconds(1));
        var (signature, timestamp) = Sign(ClientSecret, Method, Uri, Body, requestTime);

        Assert.False(HubSpotWebhookValidator.IsValid(ClientSecret, Method, Uri, Body, signature, timestamp, time));
    }

    [Fact]
    public void IsValid_MalformedTimestamp_ReturnsFalseNotThrows()
    {
        var time = new FakeTimeProvider(DateTimeOffset.UtcNow);

        var result = HubSpotWebhookValidator.IsValid(
            ClientSecret, Method, Uri, Body, "irrelevant-signature", "not-a-number", time);

        Assert.False(result);
    }

    [Fact]
    public void IsValid_OutOfRangeTimestamp_ReturnsFalseNotThrows()
    {
        var time = new FakeTimeProvider(DateTimeOffset.UtcNow);

        // A syntactically valid long that's outside the range DateTimeOffset can
        // represent — must be rejected cleanly, not throw ArgumentOutOfRangeException.
        var result = HubSpotWebhookValidator.IsValid(
            ClientSecret, Method, Uri, Body, "irrelevant-signature", long.MaxValue.ToString(), time);

        Assert.False(result);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void IsValid_MissingClientSecret_Throws(string? clientSecret)
    {
        var time = new FakeTimeProvider(DateTimeOffset.UtcNow);
        var (signature, timestamp) = Sign(ClientSecret, Method, Uri, Body, time.GetUtcNow());

        Assert.Throws<ArgumentException>(() =>
            HubSpotWebhookValidator.IsValid(clientSecret!, Method, Uri, Body, signature, timestamp, time));
    }

    [Fact]
    public void IsValid_MissingSignatureHeader_ReturnsFalseNotThrows()
    {
        var time = new FakeTimeProvider(DateTimeOffset.UtcNow);
        var (_, timestamp) = Sign(ClientSecret, Method, Uri, Body, time.GetUtcNow());

        var result = HubSpotWebhookValidator.IsValid(ClientSecret, Method, Uri, Body, null!, timestamp, time);

        Assert.False(result);
    }

    [Fact]
    public void IsValid_MissingTimestampHeader_ReturnsFalseNotThrows()
    {
        var time = new FakeTimeProvider(DateTimeOffset.UtcNow);
        var (signature, _) = Sign(ClientSecret, Method, Uri, Body, time.GetUtcNow());

        var result = HubSpotWebhookValidator.IsValid(ClientSecret, Method, Uri, Body, signature, null!, time);

        Assert.False(result);
    }
}
