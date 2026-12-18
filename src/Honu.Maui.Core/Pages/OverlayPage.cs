using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;
using ModalPage = Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific.Page;
using Page = Microsoft.Maui.Controls.Page;

namespace Honu.Maui.Pages;

/// <summary>
/// Recognises popups. A popup is a modal page presented over the full screen: the page below stays visible, so
/// the user has not left it, although MAUI raises its <see cref="Page.Disappearing"/>. Popups of
/// CommunityToolkit.Maui are such pages.
/// </summary>
internal static class OverlayPage
{
    public static bool IsOverlay(Page page)
        => ModalPage.GetModalPresentationStyle(page) == UIModalPresentationStyle.OverFullScreen;

    /// <summary>
    /// Whether a popup is the top modal page of <paramref name="navigation"/>.
    /// </summary>
    public static bool IsOpen(INavigation navigation) => navigation.ModalStack.LastOrDefault() is { } top && IsOverlay(top);

    /// <summary>
    /// The top modal page that is not a popup.
    /// </summary>
    public static Page? TopModalPage(INavigation navigation) => navigation.ModalStack.LastOrDefault(p => !IsOverlay(p));
}
