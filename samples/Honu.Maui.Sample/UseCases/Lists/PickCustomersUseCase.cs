using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// Select mode: the same list, but tapping selects and Confirm returns the selection.
/// </summary>
public sealed class PickCustomersUseCase(IEntityFlowNavigator navigator) : IUseCase
{
    public UseCaseGroup Group => UseCaseGroup.Lists;

    public string Title => "Pick customers";

    public string Description => "The list in select mode returns the selected customers";

    public async Task<string?> RunAsync()
    {
        var result = await navigator.SelectAsync<Customer>().ConfigureAwait(true);
        return result.IsConfirmed
            ? "Selected: " + string.Join(", ", result.Value!.Select(c => c.Name))
            : "Selection cancelled.";
    }
}
