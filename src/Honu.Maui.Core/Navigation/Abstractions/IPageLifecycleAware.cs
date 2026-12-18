namespace Honu.Maui.Navigation;

/// <summary>
/// Optional page lifecycle callbacks for a binding context, delivered for every page that goes through
/// <see cref="INavigationService"/> (pushed, or prepared as a root with
/// <see cref="INavigationService.PrepareRootPageAsync"/>):
/// Appearing, then Appeared one dispatcher turn later; Destroyed once the page has left the
/// navigation stack for good.
/// </summary>
public interface IPageLifecycleAware
{
    /// <summary>
    /// Called when the page is appearing.
    /// </summary>
    Task OnAppearingAsync();

    /// <summary>
    /// Called one dispatcher turn after <see cref="OnAppearingAsync"/>.
    /// </summary>
    Task OnAppearedAsync();

    /// <summary>
    /// Called when the page is disappearing (covered or removed).
    /// </summary>
    Task OnDisappearingAsync();

    /// <summary>
    /// Called when the page is loaded into the visual tree.
    /// </summary>
    Task OnLoadedAsync();

    /// <summary>
    /// Called when the page is unloaded from the visual tree.
    /// </summary>
    Task OnUnloadedAsync();

    /// <summary>
    /// Called once, when the page has left the navigation and modal stacks.
    /// </summary>
    Task OnDestroyedAsync();
}
