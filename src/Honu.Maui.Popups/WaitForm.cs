using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using Honu.Maui.Navigation;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Honu.Maui.Popups;

/// <summary>
/// <see cref="IWaitForm"/> on the toolkit popup. Each run has its own popup, so runs may overlap.
/// </summary>
internal sealed class WaitForm(INavigationService navigation, HonuPopupsOptions options, ILogger<WaitForm>? logger = null) : IWaitForm
{
    private readonly ILogger _logger = logger ?? NullLogger<WaitForm>.Instance;

    public Task RunAsync(string message, Func<Task> work)
    {
        ArgumentNullException.ThrowIfNull(work);
        return RunAsync(message, async () =>
        {
            await work().ConfigureAwait(true);
            return true;
        });
    }

    public async Task<T> RunAsync<T>(string message, Func<Task<T>> work)
    {
        ArgumentNullException.ThrowIfNull(work);

        var running = work();
        if (await Task.WhenAny(running, Task.Delay(options.WaitFormDelay)).ConfigureAwait(true) == running
            || navigation.CurrentPage is not { } page)
        {
            return await running.ConfigureAwait(true);
        }

        var popup = new Popup { Content = options.WaitFormView(message), CanBeDismissedByTappingOutsideOfPopup = false };
        var opened = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        popup.Opened += (_, _) => opened.TrySetResult();
        var showing = ShowAsync(page, popup);

        try
        {
            return await running.ConfigureAwait(true);
        }
        finally
        {
            // A popup that is still opening cannot be closed.
            await Task.WhenAny(opened.Task, showing).ConfigureAwait(true);
            await CloseAsync(popup, showing).ConfigureAwait(true);
        }
    }

    /// <summary>
    /// Completes when the popup is gone. A form that cannot be shown must not fail the work.
    /// </summary>
    private async Task ShowAsync(Page page, Popup popup)
    {
        try
        {
            await page.ShowPopupAsync(popup).ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "The wait form could not be shown.");
        }
    }

    private async Task CloseAsync(Popup popup, Task showing)
    {
        while (!showing.IsCompleted)
        {
            try
            {
                await popup.CloseAsync().ConfigureAwait(true);
                return;
            }
            catch (PopupBlockedException) when (popup.Window is { } window)
            {
                // A dialog or a modal page is open above the form.
                await ModalPoppedAsync(window, showing).ConfigureAwait(true);
            }
            catch (Exception ex) when (ex is InvalidPopupOperationException or OperationCanceledException)
            {
                _logger.LogDebug(ex, "The wait form was not closed.");
                return;
            }
        }
    }

    private static async Task ModalPoppedAsync(Window window, Task showing)
    {
        var popped = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        void OnModalPopped(object? sender, ModalPoppedEventArgs e) => popped.TrySetResult();

        window.ModalPopped += OnModalPopped;
        try
        {
            await Task.WhenAny(popped.Task, showing).ConfigureAwait(true);
        }
        finally
        {
            window.ModalPopped -= OnModalPopped;
        }
    }
}
