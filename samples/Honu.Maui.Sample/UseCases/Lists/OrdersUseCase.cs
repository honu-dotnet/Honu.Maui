using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// An entity with rules, see <see cref="OrderRules"/> and <see cref="OrderWorkflowProvider"/>.
/// </summary>
public sealed class OrdersUseCase(IEntityFlowNavigator navigator) : IUseCase
{
    public UseCaseGroup Group => UseCaseGroup.Lists;

    public string Title => "Orders";

    public string Description => "Closed orders are read-only, a link opens the customer";

    public async Task<string?> RunAsync()
    {
        await navigator.OpenListAsync<Order>().ConfigureAwait(true);
        return null;
    }
}
