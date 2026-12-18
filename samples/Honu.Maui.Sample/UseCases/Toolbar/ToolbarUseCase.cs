using Honu.Maui.Navigation;

namespace Honu.Maui.Sample;

/// <summary>
/// Toolbar items declared once, see <see cref="ToolbarPage"/>.
/// </summary>
public sealed class ToolbarUseCase(INavigationService navigation) : IUseCase
{
    public UseCaseGroup Group => UseCaseGroup.Toolbar;

    public string Title => "Reactive toolbar";

    public string Description => "Icons, captions and visibility follow the view model";

    public async Task<string?> RunAsync()
    {
        await navigation.PushAsync(new ToolbarPage(new ToolbarViewModel())).ConfigureAwait(true);
        return null;
    }
}
