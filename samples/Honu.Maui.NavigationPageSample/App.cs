using Honu.Maui.EntityFlow;
using Honu.Maui.Navigation;

namespace Honu.Maui.NavigationPageSample;

/// <summary>
/// The list of contacts in a <see cref="HonuNavigationPage"/>, which lets Honu ask before the Android back
/// button or gesture leaves an unsaved edit.
/// </summary>
public sealed class App(IEntityFlowNavigator navigator) : Application
{
    protected override Window CreateWindow(IActivationState? activationState)
        => new(new HonuNavigationPage(navigator.CreateRootListPage<Contact>())
        {
            BarBackgroundColor = Color.FromArgb("#2B7A78"),
            BarTextColor = Colors.White,
        });
}
