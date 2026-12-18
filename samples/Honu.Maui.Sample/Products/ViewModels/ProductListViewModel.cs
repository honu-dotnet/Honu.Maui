using CommunityToolkit.Mvvm.Input;
using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// Products the user can arrange: ▲ and ▼ move a row while the list is sorted by "My order".
/// </summary>
public sealed class ProductListViewModel : EntityListViewModel<Product>
{
    private readonly ProductService _products;

    public ProductListViewModel(IEntityStore<Product> store, EntityFlowContext context, ListRequest request, ProductService products)
        : base(store, context, request)
    {
        _products = products;
        MoveUpCommand = new AsyncRelayCommand<Product>(product => MoveAsync(product, -1));
        MoveDownCommand = new AsyncRelayCommand<Product>(product => MoveAsync(product, 1));
    }

    public IAsyncRelayCommand<Product> MoveUpCommand { get; }

    public IAsyncRelayCommand<Product> MoveDownCommand { get; }

    /// <summary>
    /// Moving makes sense only when every row is shown in the user's order.
    /// </summary>
    public bool CanArrange => SelectedSortOption?.Key == ProductStore.ManualOrder && string.IsNullOrEmpty(SearchString);

    /// <summary>
    /// Runs on every reload, so also after the sort or the search has changed.
    /// </summary>
    public override void InitInfiniteScrolling()
    {
        base.InitInfiniteScrolling();
        OnPropertyChanged(nameof(CanArrange));
    }

    protected override string GetPageTitle() => "Products";

    /// <summary>
    /// Swaps the product with its neighbour in the database and moves the row in the loaded list.
    /// </summary>
    private async Task MoveAsync(Product? product, int offset)
    {
        if (product is null || !CanArrange)
        {
            return;
        }

        var index = Items.IndexOf(product);
        var target = index + offset;

        if (index >= 0 && target >= 0 && target < Items.Count)
        {
            Items.Move(index, target);
            await _products.SwapAsync(product, Items[index]).ConfigureAwait(true);
        }
    }
}
