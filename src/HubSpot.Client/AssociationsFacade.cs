using HubSpot.Client.Paging;
using HubSpot.CRM.Associations;

namespace HubSpot.Client;

/// <summary>Wraps <see cref="IAssociationsClient"/> with cursor paging and <see cref="HubSpotException"/> translation.</summary>
public sealed class AssociationsFacade
{
    private readonly IAssociationsClient _client;

    internal AssociationsFacade(IAssociationsClient client)
    {
        _client = client;
    }

    /// <summary>
    /// Lists every object of <paramref name="toObjectType"/> associated with the given
    /// object, transparently following the <c>after</c> cursor.
    /// </summary>
    public IAsyncEnumerable<MultiAssociatedObjectWithLabel> ListAllAsync(
        string objectType,
        string objectId,
        string toObjectType,
        int? pageSize = null,
        CancellationToken cancellationToken = default)
    {
        return AsyncPager.EnumerateAsync<MultiAssociatedObjectWithLabel>(
            async (after, ct) =>
            {
                var page = await ExecuteAsync(() => _client.Get_crm_objects_202603_objectType_objectId_associations_toObjectType__crm_objects_202509_objectType_objectId_associations_toObjectTypeAsync(
                    objectId, objectType, toObjectType, after, pageSize, ct)).ConfigureAwait(false);
                return ((IReadOnlyList<MultiAssociatedObjectWithLabel>)page.Results.ToList(), page.Paging?.Next?.After);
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
