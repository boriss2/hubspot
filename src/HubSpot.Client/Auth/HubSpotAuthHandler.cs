using System.Net.Http.Headers;

namespace HubSpot.Client.Auth;

/// <summary>
/// Attaches a <c>Bearer</c> authorization header to every outgoing request, sourced
/// from an <see cref="ITokenProvider"/>. This is the only place HubSpot.Client sets
/// request authorization — the generated clients have no auth logic of their own.
/// </summary>
public sealed class HubSpotAuthHandler : DelegatingHandler
{
    private readonly ITokenProvider _tokenProvider;

    /// <summary>Creates a handler that authorizes requests using <paramref name="tokenProvider"/>.</summary>
    public HubSpotAuthHandler(ITokenProvider tokenProvider)
    {
        _tokenProvider = tokenProvider;
    }

    /// <inheritdoc/>
    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await _tokenProvider.GetAccessTokenAsync(cancellationToken).ConfigureAwait(false);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
    }
}
