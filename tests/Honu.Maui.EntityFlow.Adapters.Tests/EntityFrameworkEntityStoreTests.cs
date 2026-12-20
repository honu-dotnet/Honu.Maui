using Honu.Maui.EntityFlow;
using Honu.Maui.EntityFlow.EntityFrameworkCore;

namespace Honu.Maui.Tests;

public class EntityFrameworkEntityStoreTests
{
    private static EntityFrameworkEntityStore<ShopContext, Product> CreateStore(out ShopContextFactory factory)
    {
        factory = new ShopContextFactory(Guid.NewGuid().ToString());
        using (var db = factory.CreateDbContext())
        {
            db.Products.AddRange(
                new Product { Name = "Apple" },
                new Product { Name = "Avocado", Active = false },
                new Product { Name = "Banana" },
                new Product { Name = "Cherry" });
            db.SaveChanges();
        }

        var options = new EntityFrameworkQueryOptions<Product>()
            .AddSort("name", "Name", q => q.OrderBy(p => p.Name))
            .AddSort("name_desc", "Name desc", q => q.OrderByDescending(p => p.Name))
            .UseSearch((q, text) => q.Where(p => p.Name.Contains(text)))
            .UseFilter((q, f) => f is ProductFilter { Prefix: { } prefix } ? q.Where(p => p.Name.StartsWith(prefix)) : q)
            .AddPreFilter("active", q => q.Where(p => p.Active));
        return new EntityFrameworkEntityStore<ShopContext, Product>(factory, options);
    }

    [Fact]
    public async Task Query_pages_sorts_and_counts()
    {
        var store = CreateStore(out _);

        var first = await store.QueryAsync(new EntityQuery { Take = 3 });
        Assert.Equal(["Apple", "Avocado", "Banana"], first.Items.Select(p => p.Name));
        Assert.True(first.HasMore);
        Assert.Equal(4, first.TotalCount);

        var second = await store.QueryAsync(new EntityQuery { Skip = 3, Take = 3 });
        Assert.Equal("Cherry", Assert.Single(second.Items).Name);
        Assert.False(second.HasMore);

        var desc = await store.QueryAsync(new EntityQuery { SortKey = "name_desc", Take = 1 });
        Assert.Equal("Cherry", desc.Items[0].Name);
    }

    [Fact]
    public async Task Query_applies_prefilter_search_and_filter()
    {
        var store = CreateStore(out _);

        var page = await store.QueryAsync(new EntityQuery { PreFilterCode = "active", Filter = new ProductFilter { Prefix = "A" } });
        Assert.Equal("Apple", Assert.Single(page.Items).Name);

        page = await store.QueryAsync(new EntityQuery { SearchText = "an" });
        Assert.Equal("Banana", Assert.Single(page.Items).Name);
    }

    [Fact]
    public async Task Edit_session_saves_existing_and_new_entities()
    {
        var store = CreateStore(out var factory);
        var apple = (await store.QueryAsync(new EntityQuery { Take = 1 })).Items[0];

        await using (var session = await store.BeginEditAsync(new EditContext<Product>(apple, false)))
        {
            Assert.False(session.IsNew);
            session.Entity.Name = "Apricot";
            await session.SaveAsync();
        }

        await using (var session = await store.BeginEditAsync(new EditContext<Product>(null, true)))
        {
            Assert.True(session.IsNew);
            session.Entity.Name = "Date";
            await session.SaveAsync();
            Assert.False(session.Entity.IsNewObject);
        }

        await using var db = factory.CreateDbContext();
        Assert.Equal(["Apricot", "Avocado", "Banana", "Cherry", "Date"], db.Products.Select(p => p.Name).AsEnumerable().Order(StringComparer.Ordinal));
        Assert.Equal("Apricot", (await store.ReloadAsync(apple))?.Name);
    }

    [Fact]
    public async Task Discarded_session_saves_nothing()
    {
        var store = CreateStore(out var factory);
        var apple = (await store.QueryAsync(new EntityQuery { Take = 1 })).Items[0];

        await using (var session = await store.BeginEditAsync(new EditContext<Product>(apple, false)))
        {
            session.Entity.Name = "Changed";
            await session.DiscardAsync();
            await session.SaveAsync();
        }

        await using var db = factory.CreateDbContext();
        Assert.Equal("Apple", db.Products.Single(p => p.Id == apple.Id).Name);
    }
}
