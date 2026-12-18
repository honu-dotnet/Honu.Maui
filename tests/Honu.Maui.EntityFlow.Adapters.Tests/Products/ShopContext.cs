using Microsoft.EntityFrameworkCore;

namespace Honu.Maui.Tests;

public sealed class ShopContext(DbContextOptions<ShopContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}
