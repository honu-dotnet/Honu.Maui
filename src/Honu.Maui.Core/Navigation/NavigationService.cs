using Honu.Maui.Pages;
using System.Runtime.CompilerServices;
using Honu.Maui.Toolbar;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Honu.Maui.Navigation;

/// <summary>
/// The shared navigation core: interceptor pipeline, double-push guard, navigate-for-result bookkeeping,
/// page replacement, lifecycle bridging and back guards, on top of an <see cref="INavigationHost"/>.
/// </summary>
public sealed class NavigationService : IShellNavigationService
{
    private readonly ConditionalWeakTable<Page, PageTracker> _trackers = new();
    private readonly ILogger _logger;

    /// <summary>
    /// Creates the service.
    /// </summary>
    public NavigationService(INavigationHost host, IEnumerable<IPageNavigationInterceptor> interceptors, ILogger<NavigationService>? logger = null)
    {
        Host = host;
        Interceptors = interceptors.OrderBy(i => i.Order).ToArray();
        _logger = logger ?? (ILogger)NullLogger.Instance;
    }

    /// <summary>
    /// The host this service navigates through.
    /// </summary>
    public INavigationHost Host { get; }

    internal IReadOnlyList<IPageNavigationInterceptor> Interceptors { get; }

    /// <inheritdoc />
    public bool IsNavigating { get; private set; }

    /// <inheritdoc />
    public Page? CurrentPage
    {
        get
        {
            var navigation = Host.Navigation;
            return OverlayPage.TopModalPage(navigation)
                ?? PagesOf(navigation).LastOrDefault()
                ?? (Host as ShellHost)?.TabRootPage;
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<Page> NavigationStack => PagesOf(Host.Navigation);

    /// <inheritdoc />
    public async Task PrepareRootPageAsync(Page page)
    {
        ArgumentNullException.ThrowIfNull(page);
        var context = new NavigationContext(page.Navigation, NavigationOptions.Default, isForResult: false);
        await RunBeforeAsync(page, context).ConfigureAwait(true);
        Track(page);
        await RunAfterAsync(page, context).ConfigureAwait(true);
    }

    /// <inheritdoc />
    public Task PushAsync(Page page, NavigationOptions? options = null) => PushCoreAsync(page, options, isForResult: false, isModal: false);

    /// <inheritdoc />
    public Task PushModalAsync(Page page, NavigationOptions? options = null) => PushCoreAsync(page, options, isForResult: false, isModal: true);

    /// <inheritdoc />
    public async Task<NavigationResult<T>> PushForResultAsync<T>(Page page, NavigationOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(page);

        if (page.BindingContext is not IAcceptsNavigationResult<T> acceptor)
        {
            throw new InvalidOperationException(
                $"BindingContext of page {page.GetType().Name} must implement {nameof(IAcceptsNavigationResult<T>)}<{typeof(T).Name}>.");
        }

        var completion = new TaskCompletionSource<NavigationResult<T>>(TaskCreationOptions.RunContinuationsAsynchronously);
        acceptor.SetResultHandle(new NavigationResultHandle<T>(this, page, completion));

        var tracker = Track(page);
        tracker.Removed += (_, _) => completion.TrySetResult(NavigationResult<T>.Cancelled);

        if (!await PushCoreAsync(page, options, isForResult: true, isModal: false).ConfigureAwait(true))
        {
            return NavigationResult<T>.Cancelled;
        }

        return await completion.Task.ConfigureAwait(true);
    }

    /// <inheritdoc />
    public async Task PopAsync(bool animate = true)
    {
        var page = Host.Navigation.NavigationStack.LastOrDefault();
        using (Host.SuppressBackGuards())
        {
            await Host.PopAsync(animate).ConfigureAwait(true);
        }

        IsNavigating = false;
        CheckRemoved(page);
    }

    /// <inheritdoc />
    public async Task PopModalAsync(bool animate = true)
    {
        var page = Host.Navigation.ModalStack.LastOrDefault();
        using (Host.SuppressBackGuards())
        {
            await Host.PopModalAsync(animate).ConfigureAwait(true);
        }

        CheckRemoved(page);
    }

    /// <inheritdoc />
    public void RemovePages(IEnumerable<Page> pages)
    {
        ArgumentNullException.ThrowIfNull(pages);
        using (Host.SuppressBackGuards())
        {
            foreach (var page in pages.ToArray())
            {
                RemoveCore(page);
            }
        }
    }

    /// <inheritdoc />
    public async Task GoToAsync(string route, IDictionary<string, object>? parameters = null)
    {
        if (Host is not ShellHost shellHost)
        {
            throw new NotSupportedException("Route navigation requires ShellHost (UseHonuNavigation(o => o.UseShell())).");
        }

        var before = CurrentPage;
        PageVisibility.LeaveCovered(before);
        await shellHost.GoToAsync(route, parameters).ConfigureAwait(true);

        // Shell creates route pages itself, so the interceptors run on the finished page. It has appeared
        // by now; the toolbar and the lifecycle, attached only here, are told afterwards.
        if (CurrentPage is { } page && !ReferenceEquals(page, before) && !IsTracked(page))
        {
            await PrepareRootPageAsync(page).ConfigureAwait(true);
            Track(page).CatchUpAppearing();
            if (ToolbarController.TryGet(page, out var toolbar))
            {
                toolbar!.CatchUpAppearing();
            }
        }
    }

    internal bool IsTracked(Page page) => _trackers.TryGetValue(page, out _);

    /// <summary>
    /// The real pages of <paramref name="navigation"/>'s stack. Shell reports its root content as a
    /// <c>null</c> entry at index 0; it is not a pushed page and is left out.
    /// </summary>
    internal static IReadOnlyList<Page> PagesOf(INavigation navigation)
        => navigation.NavigationStack.Where(p => p is not null).ToList();

    private async Task<bool> PushCoreAsync(Page page, NavigationOptions? options, bool isForResult, bool isModal)
    {
        ArgumentNullException.ThrowIfNull(page);

        if (IsNavigating)
        {
            _logger.LogDebug("Push of {Page} ignored, a navigation is already in progress.", page.GetType().Name);
            return false;
        }

        IsNavigating = true;
        try
        {
            options ??= NavigationOptions.Default;
            var navigation = Host.Navigation;
            var context = new NavigationContext(navigation, options, isForResult);

            await RunBeforeAsync(page, context).ConfigureAwait(true);
            Track(page);

            if (page is TabbedPage tabbed
                && options.SelectedTabIndex is int tabIndex
                && tabIndex >= 0
                && tabbed.Children.Count > tabIndex)
            {
                tabbed.CurrentPage = tabbed.Children[tabIndex];
            }

            var pagesToRemove = ResolvePagesToRemove(navigation, options);
            PageVisibility.LeaveCovered(CurrentPage);

            if (isModal)
            {
                await Host.PushModalAsync(page, options.Animate).ConfigureAwait(true);
            }
            else
            {
                await Host.PushAsync(page, options.Animate).ConfigureAwait(true);
            }

            if (pagesToRemove.Count > 0)
            {
                using (Host.SuppressBackGuards())
                {
                    foreach (var pageToRemove in pagesToRemove)
                    {
                        RemoveCore(pageToRemove);
                    }
                }
            }

            await RunAfterAsync(page, context).ConfigureAwait(true);
            return true;
        }
        finally
        {
            IsNavigating = false;
        }
    }

    private static List<Page> ResolvePagesToRemove(INavigation navigation, NavigationOptions options)
    {
        if (options.ReplacePages is { Count: > 0 } explicitPages)
        {
            return explicitPages.Where(navigation.NavigationStack.Contains).ToList();
        }

        if (options.ReplaceTopCount > 0)
        {
            var stack = PagesOf(navigation);
            if (stack.Count >= options.ReplaceTopCount)
            {
                return stack.Skip(stack.Count - options.ReplaceTopCount).ToList();
            }
        }

        return [];
    }

    private void RemoveCore(Page page)
    {
        if (Host.Navigation.NavigationStack.Contains(page))
        {
            Host.RemovePage(page);
        }

        CheckRemoved(page);
    }

    private async Task RunBeforeAsync(Page page, NavigationContext context)
    {
        foreach (var interceptor in Interceptors)
        {
            await interceptor.OnBeforePushAsync(page, context).ConfigureAwait(true);
        }
    }

    private async Task RunAfterAsync(Page page, NavigationContext context)
    {
        foreach (var interceptor in Interceptors)
        {
            await interceptor.OnAfterPushAsync(page, context).ConfigureAwait(true);
        }
    }

    private PageTracker Track(Page page)
    {
        if (_trackers.TryGetValue(page, out var existing))
        {
            if (!existing.IsRemoved)
            {
                return existing;
            }

            _trackers.Remove(page);
        }

        var tracker = new PageTracker(this, page);
        _trackers.Add(page, tracker);
        tracker.Attach();

        if (page.BindingContext is IBackNavigationGuard)
        {
            Host.AttachBackGuard(page, () => page.BindingContext is IBackNavigationGuard guard ? guard.CanLeaveAsync() : ValueTask.FromResult(true));
        }

        return tracker;
    }

    internal void CheckRemoved(Page? page)
    {
        // Checked before the host: its Shell or window is gone already when the window is being destroyed.
        if (page is null || !_trackers.TryGetValue(page, out var tracker) || IsAttached(page))
        {
            return;
        }

        var navigation = Host.Navigation;
        if (!navigation.NavigationStack.Contains(page) && !navigation.ModalStack.Contains(page))
        {
            tracker.MarkRemoved();
        }
    }

    /// <summary>
    /// Whether <paramref name="page"/> still belongs to a window, though not to the active stack: a Shell root
    /// content page (Shell reports it as <c>null</c> in its stack), a page in another tab's stack or under a modal.
    /// Every container on the way up must still hold its child, so a popped page whose <c>Parent</c> is not yet
    /// cleared counts as removed.
    /// </summary>
    internal static bool IsAttached(Page page)
    {
        Element element = page;

        while (true)
        {
            switch (element.Parent)
            {
                case null:
                    return false;
                case Application:
                    return true;
                case Window window:
                    return ReferenceEquals(window.Page, element) || window.Navigation.ModalStack.Contains(element);
                case NavigationPage navigationPage when !navigationPage.Navigation.NavigationStack.Contains(element):
                    return false;
                case ShellSection section when element is Page child
                                               && !section.Stack.Contains(child)
                                               && !section.Navigation.ModalStack.Contains(child):
                    return false;
                case TabbedPage tabbed when !tabbed.Children.Contains(element):
                    return false;
                case FlyoutPage flyout when !ReferenceEquals(flyout.Flyout, element) && !ReferenceEquals(flyout.Detail, element):
                    return false;
            }

            element = element.Parent;
        }
    }

    internal void Run(Page page, Func<IPageLifecycleAware, Task> callback, string stage)
    {
        if (page.BindingContext is not IPageLifecycleAware aware)
        {
            return;
        }

        async Task Invoke()
        {
            try
            {
                await callback(aware).ConfigureAwait(true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lifecycle {Stage} of {ViewModel} failed.", stage, aware.GetType().Name);
            }
        }

        _ = Invoke();
    }
}
