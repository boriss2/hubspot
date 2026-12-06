using HubSpot.Client.Paging;
using HubSpot.CRM.LineItems;

namespace HubSpot.Client;

/// <summary>Wraps <see cref="ILineItemsClient"/> with cursor paging and <see cref="HubSpotException"/> translation.</summary>
public sealed class LineItemsFacade
{
    private readonly ILineItemsClient _client;

    internal LineItemsFacade(ILineItemsClient client)
    {
        _client = client;
    }

    /// <summary>Lists every line item, transparently following the <c>after</c> cursor.</summary>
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
                var page = await ExecuteAsync(() => _client.Get_crm_objects_202603_line_items_getPageAsync(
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
