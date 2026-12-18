using System.Net;
using System.Text.Json;
using Honu.Maui.EntityFlow;
using Honu.Maui.EntityFlow.OData;
using PanoramicData.OData.Client;

namespace Honu.Maui.Tests;

public sealed class ODataEditSessionTests
{
    private const string Loaded = """
        {"@odata.context":"https://example.test/odata/$metadata#Gadgets/$entity","Id":7,"Name":"Lamp","Note":"old","State":"Ready",
         "ShippedOn":"2026-12-01T00:00:00Z","CategoryId":3,"Category":{"Id":3,"Name":"Lights","Active":true}}
        """;

    private readonly List<string> _patches = [];
    private readonly ODataEntityStore<Gadget> _store;

    public ODataEditSessionTests()
    {
        var handler = new FakeHandler(request =>
        {
            if (request.Method == HttpMethod.Patch)
            {
                _patches.Add(request.Content!.ReadAsStringAsync().GetAwaiter().GetResult());
                return new HttpResponseMessage(HttpStatusCode.NoContent);
            }

            return FakeHandler.Json(Loaded);
        });
        var client = new ODataClient(new ODataClientOptions
        {
            BaseUrl = "https://example.test/odata/",
            HttpClient = new HttpClient(handler) { BaseAddress = new Uri("https://example.test/odata/") },
            RetryCount = 0,
        });
        _store = new ODataEntityStore<Gadget>(client, new ODataQueryOptions<Gadget>().UseEntitySet("Gadgets").UseConnectivityCheck(false));
    }

    private async Task<JsonElement> PatchAsync(Action<Gadget> edit)
    {
        await using var session = await _store.BeginEditAsync(new EditContext<Gadget>(new Gadget { Id = 7 }, false));
        edit(session.Entity);
        await session.SaveAsync();
        return JsonDocument.Parse(Assert.Single(_patches)).RootElement;
    }

    [Fact]
    public async Task Cleared_values_and_foreign_keys_are_sent_as_null()
    {
        var body = await PatchAsync(g =>
        {
            g.Note = null;
            g.ShippedOn = null;
            g.CategoryId = null;
            g.Category = null;
        });

        Assert.Equal(JsonValueKind.Null, body.GetProperty("Note").ValueKind);
        Assert.Equal(JsonValueKind.Null, body.GetProperty("ShippedOn").ValueKind);
        Assert.Equal(JsonValueKind.Null, body.GetProperty("CategoryId").ValueKind);
        Assert.Equal("Lamp", body.GetProperty("Name").GetString());
        Assert.Equal("Ready", body.GetProperty("State").GetString());
    }

    [Fact]
    public async Task A_null_reference_is_left_out_and_a_loaded_one_is_sent_as_before()
    {
        var cleared = await PatchAsync(g => g.Category = null);
        Assert.False(cleared.TryGetProperty("Category", out _));
        Assert.Equal(3, cleared.GetProperty("CategoryId").GetInt32());

        _patches.Clear();
        var kept = await PatchAsync(_ => { });
        // A loaded reference goes through the client as before (its own naming, camelCase).
        Assert.Equal(3, kept.GetProperty("Category").GetProperty("id").GetInt32());
        Assert.False(kept.TryGetProperty("IsNewObject", out _));
    }
}
