using Microsoft.EntityFrameworkCore;

namespace Honu.Maui.Tests;

public sealed class ShopContextFactory(string name) : IDbContextFactory<ShopContext>
{
    public ShopContext CreateDbContext() => new(new DbContextOptionsBuilder<ShopContext>().UseInMemoryDatabase(name).Options);
}
