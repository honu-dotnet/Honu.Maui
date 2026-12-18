using Honu.Maui.EntityFlow;
using Honu.Maui.Navigation;

namespace Honu.Maui.Sample;

/// <summary>
/// A page that may refuse to be left, see <see cref="NoteViewModel"/>.
/// </summary>
public sealed class GuardedNoteUseCase(INavigationService navigation, IEntityFlowDialogService dialogs) : IUseCase
{
    public UseCaseGroup Group => UseCaseGroup.Navigation;

    public string Title => "Guarded page";

    public string Description => "Asks before leaving with an unsaved note";

    public async Task<string?> RunAsync()
    {
        await navigation.PushAsync(new NotePage(new NoteViewModel(dialogs))).ConfigureAwait(true);
        return null;
    }
}
