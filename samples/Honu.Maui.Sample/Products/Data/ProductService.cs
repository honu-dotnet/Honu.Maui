using Microsoft.EntityFrameworkCore;

namespace Honu.Maui.Sample;

/// <summary>
/// Order of products arranged by the user.
/// </summary>
public sealed class ProductService(IDbContextFactory<ProductContext> contexts)
{
    /// <summary>
    /// Position after the last product.
    /// </summary>
    public async Task<int> GetNextPositionAsync()
    {
        await using var context = await contexts.CreateDbContextAsync().ConfigureAwait(true);
        return (await context.Products.MaxAsync(p => (int?)p.Position).ConfigureAwait(true) ?? 0) + 1;
    }

    /// <summary>
    /// Exchanges the positions of two products, in the database and in the given instances.
    /// </summary>
    public async Task SwapAsync(Product first, Product second)
    {
        (first.Position, second.Position) = (second.Position, first.Position);

        await using var context = await contexts.CreateDbContextAsync().ConfigureAwait(true);
        await SavePositionAsync(context, first).ConfigureAwait(true);
        await SavePositionAsync(context, second).ConfigureAwait(true);
    }

    private static Task SavePositionAsync(ProductContext context, Product product)
        => context.Products
            .Where(p => p.Id == product.Id)
            .ExecuteUpdateAsync(p => p.SetProperty(x => x.Position, product.Position));
}
