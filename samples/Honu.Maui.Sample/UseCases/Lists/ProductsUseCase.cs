using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// A list over the EF Core adapter whose rows the user can reorder, see <see cref="ProductListViewModel"/>.
/// </summary>
public sealed class ProductsUseCase(IEntityFlowNavigator navigator) : IUseCase
{
    public UseCaseGroup Group => UseCaseGroup.Lists;

    public string Title => "Products";

    public string Description => "EF Core with SQLite, rows arranged by hand";

    public async Task<string?> RunAsync()
    {
        await navigator.OpenListAsync<Product>().ConfigureAwait(true);
        return null;
    }
}
