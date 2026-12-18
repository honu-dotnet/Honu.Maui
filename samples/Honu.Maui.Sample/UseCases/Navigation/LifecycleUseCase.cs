using Honu.Maui.Navigation;
using Honu.Maui.Popups;

namespace Honu.Maui.Sample;

/// <summary>
/// Lifecycle callbacks delivered to the view model, see <see cref="LifecycleViewModel"/>.
/// </summary>
public sealed class LifecycleUseCase(INavigationService navigation, IDialogService dialogs) : IUseCase
{
    public UseCaseGroup Group => UseCaseGroup.Navigation;

    public string Title => "Page lifecycle";

    public string Description => "Logs when the page appears, hides and is destroyed";

    private readonly LifecycleViewModel _viewModel = new(navigation, dialogs);

    public async Task<string?> RunAsync()
    {
        await navigation.PushAsync(new LifecyclePage(_viewModel)).ConfigureAwait(true);
        return null;
    }
}
