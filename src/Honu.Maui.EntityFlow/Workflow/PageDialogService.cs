using Honu.Maui.Navigation;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// Default <see cref="IEntityFlowDialogService"/> using MAUI page dialogs.
/// </summary>
internal sealed class PageDialogService(INavigationService navigation) : IEntityFlowDialogService
{
    private Page Page => navigation.CurrentPage
        ?? Application.Current?.Windows.FirstOrDefault()?.Page
        ?? throw new InvalidOperationException("There is no page to show a dialog on.");

    public async Task<string?> ChooseAsync(string title, string cancel, IReadOnlyList<string> options)
    {
        var result = await Page.DisplayActionSheetAsync(title, cancel, null, options.ToArray()).ConfigureAwait(true);
        return string.IsNullOrEmpty(result) || result == cancel ? null : result;
    }

    public Task<bool> ConfirmAsync(string title, string message, string accept, string cancel)
        => Page.DisplayAlertAsync(title, message, accept, cancel);
}
