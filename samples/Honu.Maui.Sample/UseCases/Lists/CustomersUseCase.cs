using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// The default workflow of an entity: one call opens the list, the rest follows from the provider.
/// </summary>
public sealed class CustomersUseCase(IEntityFlowNavigator navigator) : IUseCase
{
    public UseCaseGroup Group => UseCaseGroup.Lists;

    public string Title => "Customers";

    public string Description => "Search, sort, filter, add, detail and edit";

    public async Task<string?> RunAsync()
    {
        await navigator.OpenListAsync<Customer>().ConfigureAwait(true);
        return null;
    }
}
