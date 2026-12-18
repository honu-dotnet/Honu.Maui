using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

public sealed class CustomerListViewModel(IEntityStore<Customer> store, EntityFlowContext context, ListRequest request)
    : EntityListViewModel<Customer>(store, context, request)
{
    protected override string GetPageTitle() => !IsSelectMode ? "Customers" : AllowMultipleSelection ? "Select customers" : "Select customer";

    /// <summary>
    /// The first option is the default one: when picking, customers are sorted by city.
    /// </summary>
    protected override IReadOnlyList<SortOption> GetSortOptions()
        => IsSelectMode
            ? Store.SortOptions.OrderByDescending(o => o.Key == CustomerStore.SortByCity).ToList()
            : Store.SortOptions;
}
