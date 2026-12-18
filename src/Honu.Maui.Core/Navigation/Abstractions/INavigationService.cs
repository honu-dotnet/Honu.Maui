namespace Honu.Maui.Navigation;

/// <summary>
/// Navigation of the app, the same for NavigationPage and Shell: push, push for a result, pop, modal
/// pages and page removal.
/// </summary>
public interface INavigationService
{
    /// <summary>
    /// Whether a push is in progress. A push requested meanwhile is ignored, not queued, so a second
    /// tap cannot stack a page.
    /// </summary>
    bool IsNavigating { get; }

    /// <summary>
    /// The page currently on top: the top modal page, otherwise the top of the navigation stack.
    /// </summary>
    Page? CurrentPage { get; }

    /// <summary>
    /// The pushed pages of the current navigation stack, bottom first (without Shell's null root entry).
    /// </summary>
    IReadOnlyList<Page> NavigationStack { get; }

    /// <summary>
    /// Runs the interceptor pipeline and lifecycle tracking for a page that is not pushed - typically the
    /// root page of a <see cref="NavigationPage"/> or Shell content.
    /// </summary>
    Task PrepareRootPageAsync(Page page);

    /// <summary>
    /// Pushes <paramref name="page"/> through the interceptor pipeline.
    /// </summary>
    Task PushAsync(Page page, NavigationOptions? options = null);

    /// <summary>
    /// Pushes <paramref name="page"/>, whose binding context must implement
    /// <see cref="IAcceptsNavigationResult{T}"/>, and completes when it confirms a result or leaves the stack.
    /// </summary>
    Task<NavigationResult<T>> PushForResultAsync<T>(Page page, NavigationOptions? options = null);

    /// <summary>
    /// Pops the top page without consulting back guards.
    /// </summary>
    Task PopAsync(bool animate = true);

    /// <summary>
    /// Pushes <paramref name="page"/> modally through the interceptor pipeline.
    /// </summary>
    Task PushModalAsync(Page page, NavigationOptions? options = null);

    /// <summary>
    /// Pops the top modal page without consulting back guards.
    /// </summary>
    Task PopModalAsync(bool animate = true);

    /// <summary>
    /// Removes <paramref name="pages"/> from the navigation stack without navigating.
    /// </summary>
    void RemovePages(IEnumerable<Page> pages);
}
