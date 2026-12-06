using HubSpot.Client.Paging;
using HubSpot.CRM.CustomObjects;

namespace HubSpot.Client;

/// <summary>
/// Wraps <see cref="ICustomObjectsClient"/> — the generic records endpoint generated
/// from HubSpot's "Custom Objects" API — with cursor paging and
/// <see cref="HubSpotException"/> translation. Unlike the per-type facades
/// (<see cref="ContactsFacade"/>, <see cref="DealsFacade"/>, etc.), <c>objectType</c>
/// is a runtime parameter here rather than baked into the endpoint, so this is the
/// entry point for working with records of a custom object type (or any standard
/// type) without a dedicated generated client for it.
/// </summary>
public sealed class RecordsFacade
{
    private readonly ICustomObjectsClient _client;

    internal RecordsFacade(ICustomObjectsClient client)
    {
        _client = client;
    }

    /// <summary>
    /// Lists every record of <paramref name="objectType"/> (a standard type name like
    /// <c>"contacts"</c>, or a custom object's type ID/fully-qualified name), transparently
    /// following the <c>after</c> cursor.
    /// </summary>
    public IAsyncEnumerable<SimplePublicObjectWithAssociations> ListAllAsync(
        string objectType,
        bool? archived = null,
        IEnumerable<string>? associations = null,
        IEnumerable<string>? properties = null,
        IEnumerable<string>? propertiesWithHistory = null,
        int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        return AsyncPager.EnumerateAsync<SimplePublicObjectWithAssociations>(
            async (after, ct) =>
            {
                var page = await ExecuteAsync(() => _client.Get_crm_objects_202603_objectType_getPageAsync(
                    objectType, after, archived, associations, pageSize, properties, propertiesWithHistory, ct)).ConfigureAwait(false);
                return ((IReadOnlyList<SimplePublicObjectWithAssociations>)page.Results.ToList(), page.Paging?.Next?.After);
            },
            cancellationToken);
    }

    private static async Task<T> ExecuteAsync<T>(Func<Task<T>> operation)
    {
        try
        {
            return await operation().ConfigureAwait(false);
        }
        catch (ApiException ex)
        {
            throw new HubSpotException(ex.Message, ex.StatusCode, ex.Response, ex);
        }
    }
}
