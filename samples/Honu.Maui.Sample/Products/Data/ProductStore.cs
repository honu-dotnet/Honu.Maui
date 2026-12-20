using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Honu.Maui.Sample;

/// <summary>
/// Store of products over EF Core.
/// </summary>
public static class ProductStore
{
    /// <summary>
    /// Key of the sort by <see cref="Product.Position"/>.
    /// </summary>
    public const string ManualOrder = "manual";

    public static IServiceCollection AddProductStore(this IServiceCollection services)
    {
        services.AddSingleton<IDbContextFactory<ProductContext>>(
            _ => new ProductContextFactory(Path.Combine(FileSystem.AppDataDirectory, "products.db")));
        services.AddSingleton<ProductService>();

        return services.AddEntityFrameworkEntityStore<ProductContext, Product>(options => options
            .AddSort(ManualOrder, "My order", q => q.OrderBy(p => p.Position))
            .AddSort("name", "Name", q => q.OrderBy(p => p.Name))
            .AddSort("price", "Price", q => q.OrderBy(p => p.Price).ThenBy(p => p.Name))
            .UseSearch((q, text) => q.Where(p => EF.Functions.Like(p.Name, $"%{text}%") || p.Code == text)));
    }
}
