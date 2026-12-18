using CommunityToolkit.Mvvm.ComponentModel;
using Honu.Maui.EntityFlow;
using Honu.Maui.Navigation;

namespace Honu.Maui.Sample;

/// <summary>
/// Asks before the page with a written note is left. The host calls the guard when the user goes back,
/// not when the app calls <c>PopAsync</c>.
/// </summary>
public sealed class NoteViewModel(IEntityFlowDialogService dialogs) : ObservableObject, IBackNavigationGuard
{
    private string _text = string.Empty;

    public string Text { get => _text; set => SetProperty(ref _text, value); }

    public async ValueTask<bool> CanLeaveAsync()
        => string.IsNullOrEmpty(Text)
        || await dialogs.ConfirmAsync("Leave the page?", "The note will be lost.", "Leave", "Stay").ConfigureAwait(true);
}
