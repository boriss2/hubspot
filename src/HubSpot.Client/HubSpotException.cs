namespace HubSpot.Client;

/// <summary>
/// A single exception type for failed HubSpot API calls, wrapping the status code
/// and raw response body. Each generated client group (Notes, Contacts, Companies,
/// ...) emits its own independent <c>ApiException</c> type with no shared base, so
/// each facade slice catches its own group's <c>ApiException</c> and rethrows it
/// as this type, rather than catching a common base.
/// </summary>
public sealed class HubSpotException : Exception
{
    /// <summary>The HTTP status code of the failed response.</summary>
    public int StatusCode { get; }

    /// <summary>The raw response body, if any.</summary>
    public string? ResponseBody { get; }

    /// <summary>Creates an exception wrapping a failed HubSpot API call.</summary>
    public HubSpotException(string message, int statusCode, string? responseBody, Exception innerException)
        : base(message, innerException)
    {
        StatusCode = statusCode;
        ResponseBody = responseBody;
    }
}
