using Honu.Maui.Pages;

namespace Honu.Maui.Navigation;

/// <summary>
/// Host for apps built on <see cref="NavigationPage"/> (possibly inside a <see cref="TabbedPage"/>,
/// <see cref="FlyoutPage"/> or modal). Back guards need the stack to be a <see cref="HonuNavigationPage"/>: it
/// consults them for the nav-bar back button of Android and Windows and for the Android back button and gesture.
/// iOS does not ask it, so there the button of a guarded page is replaced by Honu's own (see
/// <see cref="HonuNavigationOptions.ReplaceBackButtonOnGuardedPages"/>); the swipe-back gesture is not guarded.
/// </summary>
public sealed class NavigationPageHost : INavigationHost
{
    internal static readonly BackGuardRegistry Guards = new();

    private readonly HonuNavigationOptions _options;

    /// <summary>
    /// Creates the host with default options.
    /// </summary>
    public NavigationPageHost()
        : this(new HonuNavigationOptions())
    {
    }

    /// <summary>
    /// Creates the host.
    /// </summary>
    public NavigationPageHost(HonuNavigationOptions options)
    {
        _options = options;
    }

    /// <inheritdoc />
    public INavigation Navigation => ResolveNavigation();

    /// <inheritdoc />
    public Task PushAsync(Page page, bool animate) => Navigation.PushAsync(page, animate);

    /// <inheritdoc />
    public Task PopAsync(bool animate) => Navigation.PopAsync(animate);

    /// <inheritdoc />
    public Task PushModalAsync(Page page, bool animate) => Navigation.PushModalAsync(page, animate);

    /// <inheritdoc />
    public Task PopModalAsync(bool animate) => Navigation.PopModalAsync(animate);

    /// <inheritdoc />
    public void RemovePage(Page page) => (page.Navigation ?? Navigation).RemovePage(page);

    /// <inheritdoc />
    public void AttachBackGuard(Page page, Func<ValueTask<bool>> canLeave)
    {
        Guards.Set(page, canLeave);

        if (_options.ReplaceBackButtonOnGuardedPages && NavigationPage.GetTitleView(page) is null)
        {
            NavigationPage.SetHasBackButton(page, false);
            NavigationPage.SetTitleView(page, CreateTitleView(page, canLeave));
        }
    }

    /// <inheritdoc />
    public IDisposable SuppressBackGuards() => Guards.Suppress();

    /// <summary>
    /// Runs the guard of <paramref name="page"/>, if any; true when leaving is allowed.
    /// </summary>
    internal static async Task<bool> CanLeaveAsync(Page page)
    {
        if (Guards.IsSuppressed || !Guards.TryGet(page, out var guard))
        {
            return true;
        }

        return await guard!().ConfigureAwait(true);
    }

    private View CreateTitleView(Page page, Func<ValueTask<bool>> canLeave)
    {
        var back = new Button
        {
            Text = _options.BackButtonText,
            FontSize = 28,
            BackgroundColor = Colors.Transparent,
            Padding = 0,
            MinimumWidthRequest = 48,
            MinimumHeightRequest = 48,
            AutomationId = "Honu.Navigation.Back",
        };

        back.Clicked += async (_, _) =>
        {
            if (!await canLeave().ConfigureAwait(true))
            {
                return;
            }

            using (Guards.Suppress())
            {
                await page.Navigation.PopAsync(true).ConfigureAwait(true);
            }
        };

        var title = new Label { VerticalTextAlignment = TextAlignment.Center, FontAttributes = FontAttributes.Bold };
        title.SetBinding(Label.TextProperty, static (Page p) => p.Title, source: page);

        // The page gets its NavigationPage as the parent only when it is pushed.
        title.SetBinding(Label.TextColorProperty, static (Page p) => (p.Parent as NavigationPage)?.BarTextColor, source: page);
        back.SetBinding(Button.TextColorProperty, static (Page p) => (p.Parent as NavigationPage)?.BarTextColor, source: page);

        return new HorizontalStackLayout { Spacing = 0, Children = { back, title } };
    }

    private static INavigation ResolveNavigation()
    {
        var root = Application.Current?.Windows.FirstOrDefault()?.Page
            ?? throw new InvalidOperationException("There is no window page to navigate from.");

        var top = OverlayPage.TopModalPage(root.Navigation) ?? root;
        return Resolve(top).Navigation;
    }

    private static Page Resolve(Page page) => page switch
    {
        FlyoutPage flyout => Resolve(flyout.Detail),
        TabbedPage { CurrentPage: { } current } => Resolve(current),
        _ => page,
    };
}
