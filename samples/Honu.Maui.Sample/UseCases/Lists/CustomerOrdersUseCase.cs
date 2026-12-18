using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// Passes the customer to the order list; <see cref="OrderListViewModel"/> adds it to the query.
/// </summary>
public sealed class CustomerOrdersUseCase(IEntityFlowNavigator navigator, SampleDatabase database) : IUseCase
{
    public UseCaseGroup Group => UseCaseGroup.Lists;

    public string Title => "Orders of one customer";

    public string Description => "A list restricted by data passed in the request";

    public async Task<string?> RunAsync()
    {
        await navigator.OpenListAsync<Order>(CustomerOrders.Request(database.Customers[0])).ConfigureAwait(true);
        return null;
    }
}
