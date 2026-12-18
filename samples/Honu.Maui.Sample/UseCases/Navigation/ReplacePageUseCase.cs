using Honu.Maui.Navigation;

namespace Honu.Maui.Sample;

/// <summary>
/// Pages that replace each other, so Back always returns to the menu.
/// </summary>
public sealed class ReplacePageUseCase(INavigationService navigation) : IUseCase
{
    public UseCaseGroup Group => UseCaseGroup.Navigation;

    public string Title => "Replace a page";

    public string Description => "The next page takes the place of the current one";

    public async Task<string?> RunAsync()
    {
        await navigation.PushAsync(new StepPage(new StepViewModel(1, navigation))).ConfigureAwait(true);
        return null;
    }
}
