using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// Opens the edit page for a new entity without going through the list.
/// </summary>
public sealed class NewCustomerUseCase(IEntityFlowNavigator navigator) : IUseCase
{
    public UseCaseGroup Group => UseCaseGroup.Editing;

    public string Title => "New customer";

    public string Description => "Validation, unsaved changes, detail after save";

    public async Task<string?> RunAsync()
    {
        await navigator.CreateAsync<Customer>().ConfigureAwait(true);
        return null;
    }
}
