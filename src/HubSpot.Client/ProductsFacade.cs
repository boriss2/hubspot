using HubSpot.Client.Paging;
using HubSpot.CRM.Products;

namespace HubSpot.Client;

/// <summary>Wraps <see cref="IProductsClient"/> with cursor paging and <see cref="HubSpotException"/> translation.</summary>
public sealed class ProductsFacade
{
    private readonly IProductsClient _client;

    internal ProductsFacade(IProductsClient client)
    {
        _client = client;
    }

    /// <summary>Lists every product, transparently following the <c>after</c> cursor.</summary>
    public IAsyncEnumerable<SimplePublicObjectWithAssociations> ListAllAsync(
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
                var page = await ExecuteAsync(() => _client.Get_crm_objects_202603_products_getPageAsync(
                    after, archived, associations, pageSize, properties, propertiesWithHistory, ct)).ConfigureAwait(false);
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
