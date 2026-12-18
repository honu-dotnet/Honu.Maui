using System.Net;
using Honu.Maui.EntityFlow;
using Honu.Maui.EntityFlow.OData;
using PanoramicData.OData.Client;

namespace Honu.Maui.Tests;

/// <summary>
/// The service saved the entity, but reading it back failed: the save succeeded all the same.
/// </summary>
public sealed class ODataSaveReloadTests : IDisposable
{
    private const string Apple = """{"@odata.context":"https://example.test/odata/$metadata#Products/$entity","Id":1,"Name":"Apple","Active":true}""";

    private readonly string _directory = Path.Combine(Path.GetTempPath(), "honu-cache-tests", Guid.NewGuid().ToString("N"));
    private readonly FileEntityCache _cache;
    private readonly ODataEntityStore<Product> _store;
    private readonly List<string> _writes = [];
    private bool _readsFail;
    private bool _writesFail;
    private bool _patchReturnsEntity;
    private string _lastPatch = string.Empty;

    public ODataSaveReloadTests()
    {
        var handler = new FakeHandler(request =>
        {
            if (request.Method == HttpMethod.Get)
            {
                return _readsFail ? throw new HttpRequestException("No route to host.") : FakeHandler.Json(Apple);
            }

            if (_writesFail)
            {
                throw new HttpRequestException("No route to host.");
            }

            _writes.Add(request.Method.Method);
            if (request.Method == HttpMethod.Post)
            {
                return FakeHandler.Json(Apple, HttpStatusCode.Created);
            }

            _lastPatch = request.Content!.ReadAsStringAsync().GetAwaiter().GetResult();
            return _patchReturnsEntity ? FakeHandler.Json(Apple) : new HttpResponseMessage(HttpStatusCode.NoContent);
        });
        var client = new ODataClient(new ODataClientOptions
        {
            BaseUrl = "https://example.test/odata/",
            HttpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test/odata/") },
            RetryCount = 0,
        });
        _cache = new FileEntityCache(new FileEntityCacheOptions { Directory = _directory }, new TestKeys());
        _store = new ODataEntityStore<Product>(client, new ODataQueryOptions<Product>().UseEntitySet("Products").UseConnectivityCheck(false), _cache);
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    [Fact]
    public async Task Create_succeeds_with_the_entity_the_service_returned()
    {
        await using var session = await _store.BeginEditAsync(new EditContext<Product>(null, true));
        session.Entity.Name = "Apple";
        _readsFail = true;

        await session.SaveAsync();

        Assert.Equal(["POST"], _writes);
        Assert.Equal(1, session.Entity.Id);
    }

    [Fact]
    public async Task Update_succeeds_and_the_offline_copy_has_the_saved_values()
    {
        await using var session = await _store.BeginEditAsync(new EditContext<Product>(new Product { Id = 1 }, false));
        session.Entity.Name = "Pear";
        _readsFail = true;
        _patchReturnsEntity = true;

        await session.SaveAsync();

        Assert.Equal(["PATCH"], _writes);
        Assert.Equal("Pear", session.Entity.Name);
        Assert.Equal("Pear", (await _cache.TryGetAsync<Product>("Products", 1))!.Entity.Name);
    }

    /// <summary>
    /// After 204 the client reads the entity itself, inside the update, so a failure there looks like a failed update.
    /// </summary>
    [Fact]
    public async Task Edits_after_an_update_that_could_not_be_read_back_are_saved_by_the_next_one()
    {
        await using var session = await _store.BeginEditAsync(new EditContext<Product>(new Product { Id = 1 }, false));
        var bound = session.Entity;
        bound.Name = "Pear";
        _readsFail = true;
        await Assert.ThrowsAnyAsync<Exception>(() => session.SaveAsync());
        Assert.Same(bound, session.Entity);

        _readsFail = false;
        bound.Name = "Plum";
        await session.SaveAsync();

        Assert.Contains("Plum", _lastPatch);
    }

    [Fact]
    public async Task A_failed_write_still_fails_and_keeps_the_offline_copy()
    {
        await using var session = await _store.BeginEditAsync(new EditContext<Product>(new Product { Id = 1 }, false));
        session.Entity.Name = "Pear";
        _writesFail = true;

        await Assert.ThrowsAnyAsync<Exception>(() => session.SaveAsync());

        Assert.Equal("Apple", (await _cache.TryGetAsync<Product>("Products", 1))!.Entity.Name);
    }
}
