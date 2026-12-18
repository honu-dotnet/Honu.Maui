namespace Honu.Maui.Navigation;

/// <summary>
/// A <see cref="NavigationPage"/> that consults Honu back guards when the user goes back with the button in
/// the bar (Android, Windows) or with the Android back button or gesture. Use it as the
/// navigation root when the app relies on guarded back navigation under <see cref="NavigationPageHost"/>.
/// </summary>
public class HonuNavigationPage : NavigationPage
{
    /// <summary>
    /// Creates an empty navigation page.
    /// </summary>
    public HonuNavigationPage()
    {
    }

    /// <summary>
    /// Creates a navigation page with <paramref name="root"/>.
    /// </summary>
    public HonuNavigationPage(Page root)
        : base(root)
    {
    }

    /// <inheritdoc />
    protected override bool OnBackButtonPressed()
    {
        var top = CurrentPage;
        if (top is null || NavigationPageHost.Guards.IsSuppressed || !NavigationPageHost.Guards.TryGet(top, out _))
        {
            return base.OnBackButtonPressed();
        }

        Dispatcher.Dispatch(async () =>
        {
            if (await NavigationPageHost.CanLeaveAsync(top).ConfigureAwait(true))
            {
                using (NavigationPageHost.Guards.Suppress())
                {
                    await PopAsync(true).ConfigureAwait(true);
                }
            }
        });

        return true;
    }
}
