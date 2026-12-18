using PanoramicData.OData.Client;
using Honu.Maui.EntityFlow;
using Honu.Maui.EntityFlow.OData;

namespace Honu.Maui.Tests;

public class ODataQueryOptionsTests
{
    private static readonly ODataClient Client = new(new ODataClientOptions { BaseUrl = "https://example.test/odata/" });

    /// <summary>
    /// The request URL the store would send (without paging), decoded for readability.
    /// </summary>
    private static string Url(ODataQueryOptions<Product> options, EntityQuery query)
        => Uri.UnescapeDataString(options.ApplySort(options.ApplyFilters(Client.For<Product>("Products"), query), query.SortKey).BuildUrl());

    [Fact]
    public void Typed_filters_are_combined_with_and_and_values_encoded()
    {
        var options = new ODataQueryOptions<Product>()
            .AddPreFilter("active", q => q.Filter(p => p.Active))
            .UseSearch((q, text) => q.Filter(p => p.Name.Contains(text)))
            .UseFilter((q, f) => f is ProductFilter { Prefix: { } prefix } ? q.Filter(p => p.Name.StartsWith(prefix)) : q);

        Assert.Equal("Products", Url(options, new EntityQuery()));
        Assert.Equal(
            "Products?$filter=(Active) and (contains(Name,'O''Neil')) and (startswith(Name,'B'))",
            Url(options, new EntityQuery { PreFilterCode = "active", SearchText = "O'Neil", Filter = new ProductFilter { Prefix = "B" } }));
    }

    [Fact]
    public void Raw_strings_still_work()
    {
        var options = new ODataQueryOptions<Product>()
            .AddPreFilter("active", "Active eq true")
            .UseSearch(text => $"contains(Name,'{text}')")
            .UseFilter(f => f is ProductFilter { Prefix: { } p } ? $"startswith(Name,'{p}')" : null);

        Assert.Equal("Products?$filter=(Active eq true)", Url(options, new EntityQuery { PreFilterCode = "active" }));
        Assert.Equal(
            "Products?$filter=(Active eq true) and (contains(Name,'an')) and (startswith(Name,'B'))",
            Url(options, new EntityQuery { PreFilterCode = "active", SearchText = "an", Filter = new ProductFilter { Prefix = "B" } }));
    }

    [Fact]
    public void Order_by_falls_back_to_the_first_sort()
    {
        var options = new ODataQueryOptions<Product>()
            .AddSort("name", "Name", q => q.OrderBy(p => p.Name, false))
            .AddSort("name_desc", "Name desc", "Name desc");

        Assert.Equal("Products?$orderby=Name desc", Url(options, new EntityQuery { SortKey = "name_desc" }));
        Assert.Equal("Products?$orderby=Name", Url(options, new EntityQuery { SortKey = "unknown" }));
        Assert.Equal("Products?$orderby=Name", Url(options, new EntityQuery()));
        Assert.Equal(2, options.SortOptions.Count);
    }

    [Fact]
    public void Key_defaults_to_the_int_id()
    {
        var options = new ODataQueryOptions<Product>();
        Assert.Equal(7, options.KeySelector(new Product { Id = 7 }));
        Assert.Equal("Product", options.EntitySetName);
        Assert.Equal("Products", options.UseEntitySet("Products").EntitySetName);
    }
}
