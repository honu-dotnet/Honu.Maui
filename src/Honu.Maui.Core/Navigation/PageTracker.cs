using Honu.Maui.Pages;

namespace Honu.Maui.Navigation;

/// <summary>
/// Bridges one page's events to <see cref="IPageLifecycleAware"/> and detects removal.
/// </summary>
internal sealed class PageTracker(NavigationService owner, Page page)
{
    private readonly PageVisibility _visibility = PageVisibility.Of(page);
    private int _removed;
    private bool _hasAppeared;

    public event EventHandler? Removed;

    public bool IsRemoved => Volatile.Read(ref _removed) == 1;

    public void Attach()
    {
        _visibility.Appearing += OnAppearing;
        _visibility.Disappearing += OnDisappearing;
        page.Loaded += OnLoaded;
        page.Unloaded += OnUnloaded;
    }

    /// <summary>
    /// Reports appearing for a page that appeared before it was tracked.
    /// </summary>
    public void CatchUpAppearing()
    {
        if (!_hasAppeared)
        {
            OnAppearing(page, EventArgs.Empty);
        }
    }

    public void MarkRemoved()
    {
        if (Interlocked.Exchange(ref _removed, 1) == 1)
        {
            return;
        }

        PageVisibility.LeaveCovered(page);
        _visibility.Appearing -= OnAppearing;
        _visibility.Disappearing -= OnDisappearing;
        page.Loaded -= OnLoaded;
        page.Unloaded -= OnUnloaded;

        owner.Run(page, aware => aware.OnDestroyedAsync(), "Destroyed");
        Removed?.Invoke(this, EventArgs.Empty);
    }

    private void OnAppearing(object? sender, EventArgs e)
    {
        _hasAppeared = true;

        // Appearing, release the UI thread for a turn, then Appeared.
        owner.Run(page, async aware =>
        {
            await aware.OnAppearingAsync().ConfigureAwait(true);
            await Task.Yield();
            await aware.OnAppearedAsync().ConfigureAwait(true);
        }, "Appearing");
    }

    private void OnDisappearing(object? sender, EventArgs e) => owner.Run(page, aware => aware.OnDisappearingAsync(), "Disappearing");

    private void OnLoaded(object? sender, EventArgs e) => owner.Run(page, aware => aware.OnLoadedAsync(), "Loaded");

    private void OnUnloaded(object? sender, EventArgs e)
    {
        owner.Run(page, aware => aware.OnUnloadedAsync(), "Unloaded");
        owner.CheckRemoved(page);
    }
}
