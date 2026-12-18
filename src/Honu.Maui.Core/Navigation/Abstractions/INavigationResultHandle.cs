namespace Honu.Maui.Navigation;

/// <summary>
/// Handle given to a page pushed for a result: completes (and pops) or cancels the navigation.
/// </summary>
public interface INavigationResultHandle<T>
{
    /// <summary>
    /// Completes the navigation with <paramref name="value"/> and pops the page.
    /// </summary>
    Task CompleteAsync(T value);

    /// <summary>
    /// Cancels the navigation and pops the page.
    /// </summary>
    Task CancelAsync();
}
