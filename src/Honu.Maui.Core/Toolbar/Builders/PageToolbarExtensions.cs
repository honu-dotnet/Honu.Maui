namespace Honu.Maui.Toolbar;

/// <summary>
/// Entry points of the Honu toolbar on <see cref="Page"/>.
/// </summary>
public static class PageToolbarExtensions
{
    /// <summary>
    /// Starts a toolbar item with a stable <paramref name="identifier"/>.
    /// </summary>
    public static ToolbarItemBuilder CreateToolbarItem(this Page page, string identifier)
    {
        ArgumentNullException.ThrowIfNull(page);
        ArgumentException.ThrowIfNullOrWhiteSpace(identifier);
        return new ToolbarItemBuilder(page, identifier);
    }

    /// <summary>
    /// Removes the definition with <paramref name="identifier"/>; returns false when there was none.
    /// </summary>
    public static bool RemoveToolbarItem(this Page page, string identifier)
    {
        ArgumentNullException.ThrowIfNull(page);
        var removed = PageToolbarStore.Remove(page, identifier);
        if (removed && ToolbarController.TryGet(page, out var controller))
        {
            controller!.RequestRefresh();
        }

        return removed;
    }

    /// <summary>
    /// The definitions registered for <paramref name="page"/>, in registration order.
    /// </summary>
    public static IReadOnlyList<ToolbarItemDefinition> GetToolbarDefinitions(this Page page)
    {
        ArgumentNullException.ThrowIfNull(page);
        return PageToolbarStore.Get(page);
    }

    /// <summary>
    /// Rebuilds the page's Honu toolbar items now, whether or not the page is visible.
    /// </summary>
    public static Task RefreshToolbarAsync(this Page page)
    {
        ArgumentNullException.ThrowIfNull(page);
        var controller = ToolbarController.GetOrCreate(page);
        controller.Attach();
        return controller.RefreshAsync();
    }
}
