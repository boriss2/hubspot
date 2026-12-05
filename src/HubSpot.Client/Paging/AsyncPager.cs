using System.Runtime.CompilerServices;

namespace HubSpot.Client.Paging;

/// <summary>
/// Turns a cursor-based page fetcher into an <see cref="IAsyncEnumerable{T}"/>.
/// Deliberately independent of any generated client's paging DTOs (each HubSpot
/// API group re-emits its own, structurally-identical <c>Paging</c>/<c>NextPage</c>
/// types) — callers adapt their own response shape into <c>(Items, NextAfter)</c>.
/// </summary>
public static class AsyncPager
{
    /// <summary>
    /// Yields items across all pages, calling <paramref name="fetchPage"/> with the
    /// previous page's cursor (starting with <c>null</c>) until it returns a
    /// <c>null</c> <c>NextAfter</c>.
    /// </summary>
    public static async IAsyncEnumerable<T> EnumerateAsync<T>(
        Func<string?, CancellationToken, Task<(IReadOnlyList<T> Items, string? NextAfter)>> fetchPage,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        string? after = null;
        do
        {
            var (items, nextAfter) = await fetchPage(after, cancellationToken).ConfigureAwait(false);
            foreach (var item in items)
                yield return item;

            after = nextAfter;
        } while (after is not null);
    }
}
