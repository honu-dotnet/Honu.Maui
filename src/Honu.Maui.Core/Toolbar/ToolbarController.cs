using Honu.Maui.Pages;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Honu.Maui.Toolbar;

/// <summary>
/// Keeps one page's <see cref="Page.ToolbarItems"/> in sync with its definitions: rebuilds on
/// Appearing, clears on Disappearing and, while visible, rebuilds whenever the binding context raises
/// PropertyChanged or <see cref="IToolbarRefreshTrigger.ToolbarRefreshRequested"/>.
/// Rebuilds are serialised; requests arriving during a rebuild are coalesced into one more pass.
/// </summary>
internal sealed class ToolbarController
{
    private static readonly ConditionalWeakTable<Page, ToolbarController> Controllers = new();

    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly PageVisibility _visibility;
    private volatile bool _dirty;
    private bool _attached;
    private bool _isVisible;
    private object? _hookedContext;

    public ToolbarController(Page page)
    {
        Page = page;
        _visibility = PageVisibility.Of(page);
    }

    public Page Page { get; }

    /// <summary>
    /// True between Appearing and Disappearing.
    /// </summary>
    public bool IsVisible => _isVisible;

    public static ToolbarController GetOrCreate(Page page) => Controllers.GetValue(page, p => new ToolbarController(p));

    public static bool TryGet(Page page, out ToolbarController? controller) => Controllers.TryGetValue(page, out controller);

    public void Attach()
    {
        if (_attached)
        {
            return;
        }

        _attached = true;
        _visibility.Appearing += OnAppearing;
        _visibility.Disappearing += OnDisappearing;
        Page.BindingContextChanged += OnBindingContextChanged;
        HookContext(Page.BindingContext);
    }

    public void Detach()
    {
        if (!_attached)
        {
            return;
        }

        _attached = false;
        _visibility.Appearing -= OnAppearing;
        _visibility.Disappearing -= OnDisappearing;
        Page.BindingContextChanged -= OnBindingContextChanged;
        UnhookContext();
    }

    /// <summary>
    /// Requests a rebuild if the page is visible; otherwise the next Appearing rebuilds anyway.
    /// </summary>
    public void RequestRefresh()
    {
        if (_isVisible)
        {
            Dispatch(RefreshAsync);
        }
    }

    /// <summary>
    /// Rebuilds now (coalescing with a rebuild already running).
    /// </summary>
    public async Task RefreshAsync()
    {
        _dirty = true;

        if (!await _gate.WaitAsync(0).ConfigureAwait(true))
        {
            return;
        }

        try
        {
            while (_dirty)
            {
                _dirty = false;
                await RebuildAsync().ConfigureAwait(true);
            }
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>
    /// Builds the toolbar of a page that appeared before the controller was attached.
    /// </summary>
    internal void CatchUpAppearing()
    {
        if (!_isVisible)
        {
            OnAppearing(Page, EventArgs.Empty);
        }
    }

    internal void MarkVisible(bool visible) => _isVisible = visible;

    private void OnAppearing(object? sender, EventArgs e)
    {
        _isVisible = true;
        Dispatch(RefreshAsync);
    }

    private void OnDisappearing(object? sender, EventArgs e)
    {
        _isVisible = false;
        Dispatch(() =>
        {
            ClearOwnItems();
            return Task.CompletedTask;
        });
    }

    private void OnBindingContextChanged(object? sender, EventArgs e)
    {
        HookContext(Page.BindingContext);
        RequestRefresh();
    }

    private void HookContext(object? context)
    {
        UnhookContext();
        _hookedContext = context;

        if (context is INotifyPropertyChanged npc)
        {
            npc.PropertyChanged += OnContextPropertyChanged;
        }

        if (context is IToolbarRefreshTrigger trigger)
        {
            trigger.ToolbarRefreshRequested += OnRefreshRequested;
        }
    }

    private void UnhookContext()
    {
        if (_hookedContext is INotifyPropertyChanged npc)
        {
            npc.PropertyChanged -= OnContextPropertyChanged;
        }

        if (_hookedContext is IToolbarRefreshTrigger trigger)
        {
            trigger.ToolbarRefreshRequested -= OnRefreshRequested;
        }

        _hookedContext = null;
    }

    private void OnContextPropertyChanged(object? sender, PropertyChangedEventArgs e) => RequestRefresh();

    private void OnRefreshRequested(object? sender, EventArgs e) => RequestRefresh();

    private async Task RebuildAsync()
    {
        ClearOwnItems();

        var context = Page.BindingContext;
        var created = new List<(ToolbarItem Item, ImageSource? Icon)>();

        foreach (var definition in PageToolbarStore.Get(Page))
        {
            if (!definition.IsVisibleFor(context))
            {
                continue;
            }

            var item = definition.CreateItem(Page);
            created.Add((item, item.IconImageSource));
            Page.ToolbarItems.Add(item);
        }

        if (Page.Handler is null || created.All(c => c.Icon is null))
        {
            return;
        }

        // Android sometimes renders stale or missing icons unless they are assigned one frame after the
        // items exist, as new ImageSource instances.
        foreach (var (item, _) in created)
        {
            item.IconImageSource = null;
        }

        await Task.Delay(16).ConfigureAwait(true);

        foreach (var (item, icon) in created)
        {
            if (icon is not null && Page.ToolbarItems.Contains(item))
            {
                item.IconImageSource = CloneImageSource(icon);
            }
        }
    }

    private void ClearOwnItems()
    {
        for (var i = Page.ToolbarItems.Count - 1; i >= 0; i--)
        {
            var item = Page.ToolbarItems[i];
            if (ToolbarItemIdentity.GetIdentifier(item) is not null)
            {
                item.IconImageSource = null;
                Page.ToolbarItems.RemoveAt(i);
            }
        }
    }

    private void Dispatch(Func<Task> action)
    {
        var dispatcher = Page.Dispatcher;
        if (dispatcher is null || !dispatcher.IsDispatchRequired)
        {
            _ = RunSafe(action);
            return;
        }

        dispatcher.Dispatch(() => _ = RunSafe(action));
    }

    private static async Task RunSafe(Func<Task> action)
    {
        try
        {
            await action().ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Honu.Toolbar] {ex}");
        }
    }

    private static ImageSource CloneImageSource(ImageSource source) => source switch
    {
        FontImageSource f => new FontImageSource { Glyph = f.Glyph, FontFamily = f.FontFamily, Size = f.Size, Color = f.Color },
        FileImageSource f => new FileImageSource { File = f.File },
        UriImageSource u => new UriImageSource { Uri = u.Uri, CachingEnabled = false, CacheValidity = TimeSpan.Zero },
        _ => source,
    };
}
