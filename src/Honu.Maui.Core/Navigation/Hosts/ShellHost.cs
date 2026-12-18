using Honu.Maui.Pages;

namespace Honu.Maui.Navigation;

/// <summary>
/// Host for Shell apps. Pages are pushed as instances onto the current <see cref="ShellSection"/>
/// stack through <c>Shell.Current.Navigation</c>; back guards are enforced for every back source through
/// <see cref="Shell.Navigating"/> with a deferral; routes are available through <see cref="GoToAsync"/>.
/// </summary>
public sealed class ShellHost : INavigationHost
{
    private readonly BackGuardRegistry _guards = new();
    private Shell? _hookedShell;

    /// <inheritdoc />
    public INavigation Navigation => CurrentShell.Navigation;

    private Shell CurrentShell
    {
        get
        {
            var shell = Shell.Current ?? throw new InvalidOperationException("Shell.Current is not available; use NavigationPageHost for non-Shell apps.");
            Hook(shell);
            return shell;
        }
    }

    /// <inheritdoc />
    public Task PushAsync(Page page, bool animate) => Navigation.PushAsync(page, animate);

    /// <inheritdoc />
    public Task PopAsync(bool animate) => Navigation.PopAsync(animate);

    /// <inheritdoc />
    public Task PushModalAsync(Page page, bool animate) => Navigation.PushModalAsync(page, animate);

    /// <inheritdoc />
    public Task PopModalAsync(bool animate) => Navigation.PopModalAsync(animate);

    /// <inheritdoc />
    public void RemovePage(Page page) => Navigation.RemovePage(page);

    /// <inheritdoc />
    public void AttachBackGuard(Page page, Func<ValueTask<bool>> canLeave)
    {
        _guards.Set(page, canLeave);
        _ = CurrentShell;
    }

    /// <summary>
    /// Root page of the current tab. Shell reports it as <c>null</c> in its navigation stack.
    /// </summary>
    internal Page? TabRootPage => (CurrentShell.CurrentItem?.CurrentItem?.CurrentItem as IShellContentController)?.Page;

    /// <inheritdoc />
    public IDisposable SuppressBackGuards() => _guards.Suppress();

    /// <summary>
    /// Navigates by Shell route.
    /// </summary>
    public Task GoToAsync(string route, IDictionary<string, object>? parameters = null)
    {
        var shell = CurrentShell;
        return parameters is null ? shell.GoToAsync(route) : shell.GoToAsync(route, parameters);
    }

    private void Hook(Shell shell)
    {
        if (ReferenceEquals(_hookedShell, shell))
        {
            return;
        }

        if (_hookedShell is not null)
        {
            _hookedShell.Navigating -= OnNavigating;
        }

        shell.Navigating += OnNavigating;
        _hookedShell = shell;
    }

    private async void OnNavigating(object? sender, ShellNavigatingEventArgs e)
    {
        if (_guards.IsSuppressed || !e.CanCancel || e.Source is not (ShellNavigationSource.Pop or ShellNavigationSource.PopToRoot))
        {
            return;
        }

        // Shell reports closing a popup as a pop too; the page below stays.
        if (sender is not Shell shell
            || OverlayPage.IsOpen(shell.Navigation)
            || shell.CurrentPage is not { } page
            || !_guards.TryGet(page, out var guard))
        {
            return;
        }

        var deferral = e.GetDeferral();
        try
        {
            if (!await guard!().ConfigureAwait(true))
            {
                e.Cancel();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Honu.Navigation] Back guard failed: {ex}");
        }
        finally
        {
            deferral.Complete();
        }
    }
}
