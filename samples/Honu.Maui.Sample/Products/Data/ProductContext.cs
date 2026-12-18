using Microsoft.EntityFrameworkCore;

namespace Honu.Maui.Sample;

public sealed class ProductContext(DbContextOptions<ProductContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        // SQLite cannot sort decimals.
        => modelBuilder.Entity<Product>().Property(p => p.Price).HasConversion<double>();
}
