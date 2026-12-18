using Honu.Maui.Navigation;

namespace Honu.Maui.Sample;

/// <summary>
/// Pushes a page and waits for its result. Leaving the page any other way cancels it.
/// </summary>
public sealed class RatingUseCase(INavigationService navigation) : IUseCase
{
    public UseCaseGroup Group => UseCaseGroup.Navigation;

    public string Title => "Page with a result";

    public string Description => "Awaits the value the page returns";

    public async Task<string?> RunAsync()
    {
        var page = new RatingPage(new RatingViewModel());
        var result = await navigation.PushForResultAsync<int>(page).ConfigureAwait(true);
        return result.IsConfirmed ? $"Rated {result.Value} of 5." : "Not rated.";
    }
}
