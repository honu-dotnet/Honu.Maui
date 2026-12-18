namespace Honu.Maui.Navigation;

/// <summary>
/// Shell-only extension of <see cref="INavigationService"/> adding route navigation. Nothing in
/// EntityFlow depends on it.
/// </summary>
public interface IShellNavigationService : INavigationService
{
    /// <summary>
    /// Navigates to a Shell <paramref name="route"/>; interceptors run on the resolved page.
    /// </summary>
    Task GoToAsync(string route, IDictionary<string, object>? parameters = null);
}
