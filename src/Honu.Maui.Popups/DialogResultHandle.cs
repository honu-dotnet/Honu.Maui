using CommunityToolkit.Maui.Views;
using Honu.Maui.Navigation;

namespace Honu.Maui.Popups;

/// <summary>
/// Keeps the result of a dialog and closes it. Only the first call counts.
/// </summary>
internal sealed class DialogResultHandle<T>(Popup popup) : INavigationResultHandle<T>
{
    private bool _isCompleted;

    public NavigationResult<T> Result { get; private set; } = NavigationResult<T>.Cancelled;

    public Task CompleteAsync(T value) => CloseAsync(NavigationResult<T>.Confirmed(value));

    public Task CancelAsync() => CloseAsync(NavigationResult<T>.Cancelled);

    private async Task CloseAsync(NavigationResult<T> result)
    {
        if (_isCompleted)
        {
            return;
        }

        _isCompleted = true;
        Result = result;

        try
        {
            await popup.CloseAsync().ConfigureAwait(true);
        }
        catch
        {
            // Still open, so the user can answer again.
            _isCompleted = false;
            Result = NavigationResult<T>.Cancelled;
            throw;
        }
    }
}
