using Honu.Maui.Popups;

namespace Honu.Maui.Sample;

/// <summary>
/// The view model of <see cref="RatingUseCase"/> in a dialog: a view model that returns a result does not
/// know whether it is on a page or in a dialog.
/// </summary>
public sealed class RatingDialogUseCase(IDialogService dialogs) : IUseCase
{
    public UseCaseGroup Group => UseCaseGroup.Popups;

    public string Title => "Dialog with a result";

    public string Description => "Awaits the value; a tap outside cancels";

    public async Task<string?> RunAsync()
    {
        var result = await dialogs.ShowForResultAsync<int>(new RatingDialog(new RatingViewModel())).ConfigureAwait(true);
        return result.IsConfirmed ? $"Rated {result.Value} of 5." : "Not rated.";
    }
}
