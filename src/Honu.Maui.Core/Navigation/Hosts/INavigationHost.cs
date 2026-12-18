namespace Honu.Maui.Navigation;

/// <summary>
/// Thin adapter between the shared navigation core and a navigation model (NavigationPage or Shell):
/// supplies the current <see cref="INavigation"/>, performs push/pop/remove and enforces back guards.
/// </summary>
public interface INavigationHost
{
    /// <summary>
    /// The <see cref="INavigation"/> of the currently active stack.
    /// </summary>
    INavigation Navigation { get; }

    /// <summary>
    /// Pushes onto the current stack.
    /// </summary>
    Task PushAsync(Page page, bool animate);

    /// <summary>
    /// Pops the current stack.
    /// </summary>
    Task PopAsync(bool animate);

    /// <summary>
    /// Pushes a modal page.
    /// </summary>
    Task PushModalAsync(Page page, bool animate);

    /// <summary>
    /// Pops a modal page.
    /// </summary>
    Task PopModalAsync(bool animate);

    /// <summary>
    /// Removes a page from the current stack.
    /// </summary>
    void RemovePage(Page page);

    /// <summary>
    /// Makes user-initiated back navigation from <paramref name="page"/> ask <paramref name="canLeave"/> first.
    /// </summary>
    void AttachBackGuard(Page page, Func<ValueTask<bool>> canLeave);

    /// <summary>
    /// Suspends back guards until the returned scope is disposed, for programmatic navigation.
    /// </summary>
    IDisposable SuppressBackGuards();
}
