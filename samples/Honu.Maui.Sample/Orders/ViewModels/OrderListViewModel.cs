using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// All orders, or the orders of one customer when opened with <see cref="CustomerOrders.Request"/>.
/// </summary>
public sealed class OrderListViewModel(IEntityStore<Order> store, EntityFlowContext context, ListRequest request)
    : EntityListViewModel<Order>(store, context, request)
{
    private Customer? Customer => CustomerOrders.GetCustomer(Request);

    /// <summary>
    /// Add on a customer's list starts with that customer.
    /// </summary>
    public override EditContext<Order>? CreateEntityEditContext()
        => Customer is { } customer ? CustomerOrders.NewOrder(customer) : null;

    protected override string GetPageTitle() => "Orders";

    /// <summary>
    /// The place to change what the list asks the store for.
    /// </summary>
    protected override EntityQuery BuildQuery(int skip, int take)
    {
        var query = base.BuildQuery(skip, take);
        return Customer is { } customer
            ? query with { Filter = new OrderFilter { CustomerId = customer.Id } }
            : query;
    }
}
