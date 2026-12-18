using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// Prefills a new entity with an <see cref="EditContext{TEntity}"/>.
/// </summary>
public sealed class NewOrderUseCase(IEntityFlowNavigator navigator, SampleDatabase database) : IUseCase
{
    public UseCaseGroup Group => UseCaseGroup.Editing;

    public string Title => "New order of a customer";

    public string Description => "The edit page opens with the customer filled in";

    public async Task<string?> RunAsync()
    {
        await navigator.CreateAsync(CustomerOrders.NewOrder(database.Customers[0])).ConfigureAwait(true);
        return null;
    }
}
