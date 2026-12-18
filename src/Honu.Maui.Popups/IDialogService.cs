using CommunityToolkit.Maui;
using Honu.Maui.Navigation;

namespace Honu.Maui.Popups;

/// <summary>
/// Shows a view as a dialog above the current page. The page stays visible and does not get
/// <see cref="IPageLifecycleAware"/> calls.
/// </summary>
public interface IDialogService
{
    /// <summary>
    /// Shows <paramref name="content"/> and waits for its result. The binding context of the content must be
    /// <see cref="IAcceptsNavigationResult{T}"/>, the same contract as for a page pushed for a result. Closing the
    /// dialog any other way (a tap outside, back, navigation) cancels it.
    /// </summary>
    /// <param name="content">Content of the dialog.</param>
    /// <param name="options">Look and behaviour of the popup; <c>null</c> for the defaults of the toolkit.</param>
    Task<NavigationResult<T>> ShowForResultAsync<T>(View content, IPopupOptions? options = null);
}
