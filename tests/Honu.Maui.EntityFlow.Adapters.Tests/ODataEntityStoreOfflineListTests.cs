using Honu.Maui.EntityFlow;
using Honu.Maui.EntityFlow.OData;
using PanoramicData.OData.Client;

namespace Honu.Maui.Tests;

public sealed class ODataEntityStoreOfflineListTests : IDisposable
{
    private const string Products = """
        {"@odata.context":"https://example.test/odata/$metadata#Products","@odata.count":2,"value":[
          {"Id":1,"Name":"Apple","Active":true},{"Id":2,"Name":"Banana","Active":false}]}
        """;

    private const string Apple = """{"Id":1,"Name":"Apple","Active":true}""";
    private const string Banana = """{"Id":2,"Name":"Banana","Active":false}""";

    private readonly string _directory = Path.Combine(Path.GetTempPath(), "honu-cache-tests", Guid.NewGuid().ToString("N"));
    private readonly FakeHandler _handler = new(Online);
    private readonly FileEntityCache _cache;

    public ODataEntityStoreOfflineListTests()
        => _cache = new FileEntityCache(new FileEntityCacheOptions { Directory = _directory }, new TestKeys());

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    private static HttpResponseMessage Online(HttpRequestMessage request)
    {
        var path = request.RequestUri!.AbsolutePath;
        return FakeHandler.Json(path.EndsWith("(1)", StringComparison.Ordinal) ? Apple : path.EndsWith("(2)", StringComparison.Ordinal) ? Banana : Products);
    }

    private ExposedStore CreateStore(Action<ODataQueryOptions<Product>>? configure = null)
    {
        var client = new ODataClient(new ODataClientOptions
        {
            BaseUrl = "https://example.test/odata/",
            HttpClient = new HttpClient(_handler) { BaseAddress = new Uri("https://example.test/odata/") },
            RetryCount = 0,
        });
        var options = new ODataQueryOptions<Product>().UseEntitySet("Products").UseConnectivityCheck(false);
        configure?.Invoke(options);
        return new ExposedStore(client, options, _cache);
    }

    /// <summary>
    /// Opens the details of Apple and Banana online, so both are cached (Banana most recently).
    /// </summary>
    private static async Task CacheBothAsync(ExposedStore store)
    {
        await store.BeginEditAsync(new EditContext<Product>(new Product { Id = 1 }, false));
        await Task.Delay(10);
        await store.BeginEditAsync(new EditContext<Product>(new Product { Id = 2 }, false));
    }

    [Fact]
    public async Task Online_list_is_not_an_offline_copy()
    {
        var page = await CreateStore().QueryAsync(new EntityQuery());
        Assert.False(page.IsOfflineCopy);
        Assert.Equal(2, page.Items.Count);
    }

    [Fact]
    public async Task Unreachable_service_shows_cached_entities_most_recent_first()
    {
        var store = CreateStore();
        await CacheBothAsync(store);
        _handler.Respond = _ => throw new HttpRequestException("Connection refused.");

        var page = await store.QueryAsync(new EntityQuery());

        Assert.True(page.IsOfflineCopy);
        Assert.False(page.HasMore);
        Assert.Equal(2, page.TotalCount);
        Assert.Equal(["Banana", "Apple"], page.Items.Select(p => p.Name));
    }

    [Fact]
    public async Task Offline_query_is_applied_to_the_cached_entities()
    {
        var store = CreateStore(o => o.UseOfflineQuery((items, query) => query.PreFilterCode == "active" ? items.Where(p => p.Active) : items));
        await CacheBothAsync(store);
        _handler.Respond = _ => throw new HttpRequestException("Connection refused.");

        var page = await store.QueryAsync(new EntityQuery { PreFilterCode = "active" });
        Assert.Equal("Apple", Assert.Single(page.Items).Name);
    }

    [Fact]
    public async Task Nothing_cached_or_a_later_page_throws_an_offline_error()
    {
        var store = CreateStore();
        _handler.Respond = _ => throw new HttpRequestException("Connection refused.");
        await Assert.ThrowsAsync<EntityStoreOfflineException>(() => store.QueryAsync(new EntityQuery()));

        _handler.Respond = Online;
        await CacheBothAsync(store);
        _handler.Respond = _ => throw new HttpRequestException("Connection refused.");
        store.Now += TimeSpan.FromHours(1);
        await Assert.ThrowsAsync<EntityStoreOfflineException>(() => store.QueryAsync(new EntityQuery { Skip = 20 }));
    }

    [Fact]
    public async Task A_service_that_does_not_answer_times_out_to_the_cache()
    {
        var store = CreateStore(o => o.UseOfflineTimeout(TimeSpan.FromMilliseconds(200)));
        await CacheBothAsync(store);
        _handler.Hang = true;

        var started = DateTime.UtcNow;
        var page = await store.QueryAsync(new EntityQuery());
        var detail = (ICachedEntitySession)await store.BeginEditAsync(new EditContext<Product>(new Product { Id = 1 }, false));

        Assert.True(page.IsOfflineCopy);
        Assert.NotNull(detail.CachedAt);
        Assert.True(DateTime.UtcNow - started < TimeSpan.FromSeconds(10));
    }

    [Fact]
    public async Task Client_retries_and_http_timeouts_stay_within_the_offline_timeout()
    {
        await CacheBothAsync(CreateStore());
        _handler.Hang = true;
        var client = new ODataClient(new ODataClientOptions
        {
            BaseUrl = "https://example.test/odata/",
            HttpClient = new HttpClient(_handler) { BaseAddress = new Uri("https://example.test/odata/"), Timeout = TimeSpan.FromMilliseconds(300) },
        });
        var store = new ExposedStore(client, new ODataQueryOptions<Product>().UseEntitySet("Products").UseConnectivityCheck(false).UseOfflineTimeout(TimeSpan.FromMilliseconds(500)), _cache);

        var started = DateTime.UtcNow;
        var page = await store.QueryAsync(new EntityQuery());

        Assert.True(page.IsOfflineCopy);
        Assert.True(DateTime.UtcNow - started < TimeSpan.FromSeconds(3));
    }

    [Fact]
    public async Task After_a_failure_reads_skip_the_service_until_the_retry_interval_passes()
    {
        var store = CreateStore(o => o.UseOfflineRetryInterval(TimeSpan.FromSeconds(30)));
        await CacheBothAsync(store);
        _handler.Respond = _ => throw new HttpRequestException("Connection refused.");

        await store.QueryAsync(new EntityQuery());
        var requests = _handler.Requests;

        Assert.True((await store.QueryAsync(new EntityQuery())).IsOfflineCopy);
        Assert.NotNull(((ICachedEntitySession)await store.BeginEditAsync(new EditContext<Product>(new Product { Id = 2 }, false))).CachedAt);
        Assert.Equal(requests, _handler.Requests);

        _handler.Respond = Online;
        store.Now += TimeSpan.FromSeconds(31);
        Assert.False((await store.QueryAsync(new EntityQuery())).IsOfflineCopy);
        Assert.Equal(requests + 1, _handler.Requests);
    }

    [Fact]
    public async Task Without_a_cache_nothing_changes()
    {
        var client = new ODataClient(new ODataClientOptions
        {
            BaseUrl = "https://example.test/odata/",
            HttpClient = new HttpClient(_handler) { BaseAddress = new Uri("https://example.test/odata/") },
            RetryCount = 0,
        });
        var store = new ODataEntityStore<Product>(client, new ODataQueryOptions<Product>().UseEntitySet("Products").UseConnectivityCheck(false));
        _handler.Respond = _ => throw new HttpRequestException("Connection refused.");

        await Assert.ThrowsAsync<HttpRequestException>(() => store.QueryAsync(new EntityQuery()));
    }
}
