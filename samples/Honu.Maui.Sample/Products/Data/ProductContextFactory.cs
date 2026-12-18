using Microsoft.EntityFrameworkCore;

namespace Honu.Maui.Sample;

/// <summary>
/// Creates contexts over one database file. The first context creates the database and its sample data,
/// so the app does not have to wait for it at startup.
/// </summary>
public sealed class ProductContextFactory : IDbContextFactory<ProductContext>
{
    private static readonly string[] Names = ["Anchor", "Buoy", "Compass", "Dinghy", "Flag", "Lantern", "Map", "Oar", "Paddle", "Rope", "Sail", "Whistle"];

    private readonly DbContextOptions<ProductContext> _options;
    private readonly Lazy<bool> _database;

    public ProductContextFactory(string databasePath)
    {
        _options = new DbContextOptionsBuilder<ProductContext>().UseSqlite($"Data Source={databasePath}").Options;
        _database = new Lazy<bool>(CreateDatabase);
    }

    public ProductContext CreateDbContext()
    {
        _ = _database.Value;
        return new ProductContext(_options);
    }

    private bool CreateDatabase()
    {
        using var context = new ProductContext(_options);

        if (!context.Database.EnsureCreated())
        {
            return false;
        }

        for (var i = 0; i < Names.Length; i++)
        {
            context.Products.Add(new Product { Code = $"P{i + 1:000}", Name = Names[i], Price = 90 + (i * 370 % 1000), Position = i + 1 });
        }

        context.SaveChanges();
        return true;
    }
}
