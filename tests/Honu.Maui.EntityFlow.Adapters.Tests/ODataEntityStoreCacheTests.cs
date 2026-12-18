using System.Net;
using Honu.Maui.EntityFlow;
using Honu.Maui.EntityFlow.OData;
using PanoramicData.OData.Client;

namespace Honu.Maui.Tests;

public sealed class ODataEntityStoreCacheTests : IDisposable
{
    private const string Apple = """{"@odata.context":"https://example.test/odata/$metadata#Products/$entity","Id":1,"Name":"Apple","Active":true}""";

    private readonly string _directory = Path.Combine(Path.GetTempPath(), "honu-cache-tests", Guid.NewGuid().ToString("N"));
    private readonly FakeHandler _handler = new(_ => FakeHandler.Json(Apple));
    private readonly FileEntityCache _cache;
    private readonly ExposedStore _store;

    public ODataEntityStoreCacheTests()
    {
        _cache = new FileEntityCache(new FileEntityCacheOptions { Directory = _directory }, new TestKeys());
        var client = new ODataClient(new ODataClientOptions
        {
            BaseUrl = "https://example.test/odata/",
            HttpClient = new HttpClient(_handler) { BaseAddress = new Uri("https://example.test/odata/") },
            RetryCount = 0,
        });
        var options = new ODataQueryOptions<Product>().UseEntitySet("Products").UseConnectivityCheck(false);
        _store = new ExposedStore(client, options, _cache);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    private Task<IEntityEditSession<Product>> OpenAsync() => _store.BeginEditAsync(new EditContext<Product>(new Product { Id = 1 }, false));

    [Fact]
    public async Task Online_load_is_cached_and_offline_load_uses_the_copy()
    {
        var online = await OpenAsync();
        Assert.Equal("Apple", online.Entity.Name);
        Assert.Null(((ICachedEntitySession)online).CachedAt);

        _handler.Respond = _ => throw new HttpRequestException("No route to host.");
        var offline = await OpenAsync();

        Assert.Equal("Apple", offline.Entity.Name);
        Assert.NotNull(((ICachedEntitySession)offline).CachedAt);
        await Assert.ThrowsAsync<EntityStoreOfflineException>(() => offline.SaveAsync());
    }

    [Fact]
    public async Task Offline_without_a_copy_throws_an_offline_error_with_the_original_inside()
    {
        _handler.Respond = _ => throw new HttpRequestException("No route to host.");
        var ex = await Assert.ThrowsAsync<EntityStoreOfflineException>(OpenAsync);
        Assert.IsType<HttpRequestException>(ex.InnerException);
    }

    [Fact]
    public async Task Server_errors_do_not_fall_back_to_the_cache()
    {
        await OpenAsync();
        _handler.Respond = _ => FakeHandler.Json("""{"error":{"code":"500","message":"Boom"}}""", HttpStatusCode.InternalServerError);

        var ex = await Record.ExceptionAsync(OpenAsync);
        Assert.NotNull(ex);
        Assert.False(_store.Classify(ex, CancellationToken.None));
    }

    [Fact]
    public async Task Gateway_errors_fall_back_to_the_cache()
    {
        await OpenAsync();
        _handler.Respond = _ => FakeHandler.Json("""{"error":{"code":"503","message":"Down"}}""", HttpStatusCode.ServiceUnavailable);

        var offline = await OpenAsync();
        Assert.NotNull(((ICachedEntitySession)offline).CachedAt);
    }

    [Fact]
    public async Task Deleted_entity_is_removed_from_the_cache()
    {
        await OpenAsync();
        Assert.NotNull(await _cache.TryGetAsync<Product>("Products", 1));

        _handler.Respond = _ => FakeHandler.Json("""{"error":{"code":"404","message":"Not found"}}""", HttpStatusCode.NotFound);
        Assert.Null(await _store.ReloadAsync(new Product { Id = 1 }));
        Assert.Null(await _cache.TryGetAsync<Product>("Products", 1));
    }

    [Fact]
    public void Connectivity_failures_are_classified()
    {
        var none = CancellationToken.None;
        Assert.True(_store.Classify(new EntityStoreOfflineException(), none));
        Assert.True(_store.Classify(new HttpRequestException("x", new System.Net.Sockets.SocketException()), none));
        Assert.True(_store.Classify(new TaskCanceledException(), none));
        Assert.False(_store.Classify(new TaskCanceledException(), new CancellationToken(true)));
        Assert.False(_store.Classify(new HttpRequestException("x", null, HttpStatusCode.Unauthorized), none));
        Assert.True(_store.Classify(new HttpRequestException("x", null, HttpStatusCode.GatewayTimeout), none));
        Assert.False(_store.Classify(new InvalidOperationException(), none));

        // Android: AndroidMessageHandler wraps java.net errors in WebException.
        Assert.True(_store.Classify(new WebException("failed to connect after 5000ms", new Java.Net.SocketTimeoutException()), none));
        Assert.True(_store.Classify(new HttpRequestException("x", new Java.Net.SocketTimeoutException()), none));
        Assert.True(_store.Classify(new WebException("x", WebExceptionStatus.ConnectFailure), none));
    }

    [Fact]
    public async Task Caching_can_be_turned_off_per_entity()
    {
        var client = new ODataClient(new ODataClientOptions
        {
            BaseUrl = "https://example.test/odata/",
            HttpClient = new HttpClient(_handler) { BaseAddress = new Uri("https://example.test/odata/") },
            RetryCount = 0,
        });
        var store = new ODataEntityStore<Product>(client, new ODataQueryOptions<Product>().UseEntitySet("Products").UseConnectivityCheck(false).UseOfflineCache(false), _cache);

        await store.BeginEditAsync(new EditContext<Product>(new Product { Id = 1 }, false));
        Assert.Null(await _cache.TryGetAsync<Product>("Products", 1));
    }
}
