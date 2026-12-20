using Honu.Maui.EntityFlow;
using Honu.Maui.EntityFlow.EntityFrameworkCore;
using Honu.Maui.EntityFlow.OData;
using Microsoft.EntityFrameworkCore;
using PanoramicData.OData.Client;

namespace Honu.Maui.Tests;

/// <summary>
/// Two stores of one entity: the default one and one registered under a key.
/// </summary>
public class KeyedStoreTests
{
    [Fact]
    public async Task Ef_keyed_store_has_its_own_sort_and_search()
    {
        var factory = new ShopContextFactory(Guid.NewGuid().ToString());
        using (var db = factory.CreateDbContext())
        {
            db.Products.AddRange(new Product { Name = "Apple" }, new Product { Name = "Pineapple" });
            db.SaveChanges();
        }

        var services = new ServiceCollection()
            .AddSingleton<IDbContextFactory<ShopContext>>(factory)
            .AddEntityFrameworkEntityStore<ShopContext, Product>(o => o
                .AddSort("name", "Name", q => q.OrderBy(p => p.Name))
                .UseSearch((q, text) => q.Where(p => p.Name.Contains(text))))
            .AddEntityFrameworkEntityStore<ShopContext, Product>("picker", o => o
                .AddSort("name_desc", "Name desc", q => q.OrderByDescending(p => p.Name))
                .UseSearch((q, text) => q.Where(p => p.Name.StartsWith(text))))
            .BuildServiceProvider();

        var list = services.GetRequiredService<IEntityStore<Product>>();
        var picker = services.GetRequiredKeyedService<IEntityStore<Product>>("picker");

        Assert.Equal("name", Assert.Single(list.SortOptions).Key);
        Assert.Equal("name_desc", Assert.Single(picker.SortOptions).Key);
        Assert.Equal(["Apple", "Pineapple"], (await list.QueryAsync(new EntityQuery())).Items.Select(p => p.Name));
        Assert.Equal(["Pineapple", "Apple"], (await picker.QueryAsync(new EntityQuery())).Items.Select(p => p.Name));
        Assert.Equal(2, (await list.QueryAsync(new EntityQuery { SearchText = "pple" })).Items.Count);
        Assert.Empty((await picker.QueryAsync(new EntityQuery { SearchText = "pple" })).Items);

        Assert.NotSame(picker, services.GetRequiredKeyedService<IEntityStore<Product>>("picker"));
        Assert.Equal("name", Assert.Single(services.GetRequiredService<EntityFrameworkQueryOptions<Product>>().SortOptions).Key);
    }

    [Fact]
    public void OData_keyed_store_has_its_own_options()
    {
        var services = new ServiceCollection()
            .AddSingleton(new ODataClient(new ODataClientOptions { BaseUrl = "https://example.test/odata/" }))
            .AddODataEntityStore<Product>(o => o.UseEntitySet("Products").AddSort("name", "Name", "Name asc"))
            .AddODataEntityStore<Product>("picker", o => o.UseEntitySet("Products").AddSort("id", "Id", "Id asc"))
            .BuildServiceProvider();

        Assert.Equal("name", Assert.Single(services.GetRequiredService<IEntityStore<Product>>().SortOptions).Key);
        var picker = services.GetRequiredKeyedService<IEntityStore<Product>>("picker");
        Assert.Equal("id", Assert.Single(picker.SortOptions).Key);
        Assert.NotSame(picker, services.GetRequiredKeyedService<IEntityStore<Product>>("picker"));
        Assert.Equal("id", Assert.Single(services.GetRequiredKeyedService<ODataQueryOptions<Product>>("picker").SortOptions).Key);
    }
}
