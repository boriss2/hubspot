using HubSpot.Client.Paging;

namespace HubSpot.Client.Tests.Paging;

public class AsyncPagerTests
{
    [Fact]
    public async Task EnumerateAsync_SinglePage_YieldsItemsAndFetchesOnce()
    {
        var fetchCount = 0;

        var items = await CollectAsync(AsyncPager.EnumerateAsync<int>((after, ct) =>
        {
            fetchCount++;
            Assert.Null(after);
            return Task.FromResult<(IReadOnlyList<int> Items, string? NextAfter)>(([1, 2, 3], null));
        }));

        Assert.Equal(new[] { 1, 2, 3 }, items);
        Assert.Equal(1, fetchCount);
    }

    [Fact]
    public async Task EnumerateAsync_MultiplePages_ChainsCursorAndYieldsAllItems()
    {
        var seenCursors = new List<string?>();

        var items = await CollectAsync(AsyncPager.EnumerateAsync<int>((after, ct) =>
        {
            seenCursors.Add(after);
            return Task.FromResult(after switch
            {
                null => ((IReadOnlyList<int>)new[] { 1, 2 }, (string?)"page2"),
                "page2" => ((IReadOnlyList<int>)new[] { 3, 4 }, (string?)null),
                _ => throw new InvalidOperationException("unexpected cursor"),
            });
        }));

        Assert.Equal(new[] { 1, 2, 3, 4 }, items);
        Assert.Equal(new string?[] { null, "page2" }, seenCursors);
    }

    [Fact]
    public async Task EnumerateAsync_EmptyPageWithCursor_KeepsGoing()
    {
        var items = await CollectAsync(AsyncPager.EnumerateAsync<int>((after, ct) =>
        {
            return Task.FromResult(after switch
            {
                null => ((IReadOnlyList<int>)Array.Empty<int>(), (string?)"page2"),
                "page2" => ((IReadOnlyList<int>)new[] { 42 }, (string?)null),
                _ => throw new InvalidOperationException("unexpected cursor"),
            });
        }));

        Assert.Equal(new[] { 42 }, items);
    }

    [Fact]
    public async Task EnumerateAsync_EmptyPageWithoutCursor_StopsCleanly()
    {
        var items = await CollectAsync(AsyncPager.EnumerateAsync<int>((after, ct) =>
            Task.FromResult<(IReadOnlyList<int> Items, string? NextAfter)>((Array.Empty<int>(), null))));

        Assert.Empty(items);
    }

    [Fact]
    public async Task EnumerateAsync_PropagatesCancellation()
    {
        using var cts = new CancellationTokenSource();

        var enumerator = AsyncPager.EnumerateAsync<int>((after, ct) =>
        {
            ct.ThrowIfCancellationRequested();
            return Task.FromResult<(IReadOnlyList<int> Items, string? NextAfter)>(([1], "more"));
        }, cts.Token).GetAsyncEnumerator();

        await enumerator.MoveNextAsync();
        cts.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => await enumerator.MoveNextAsync());
    }

    private static async Task<List<T>> CollectAsync<T>(IAsyncEnumerable<T> source)
    {
        var result = new List<T>();
        await foreach (var item in source)
            result.Add(item);
        return result;
    }
}
