using Honu.Maui.Navigation;

namespace Honu.Maui.Tests;

public class NavigationPageHostTests
{
    [Fact]
    public void The_bar_of_a_guarded_page_uses_the_text_color_of_its_navigation_page()
    {
        var page = new ContentPage { Title = "Note" };
        var options = new HonuNavigationOptions { ReplaceBackButtonOnGuardedPages = true };
        new NavigationPageHost(options).AttachBackGuard(page, () => ValueTask.FromResult(true));

        _ = new HonuNavigationPage(page) { BarTextColor = Colors.White };

        var bar = Assert.IsType<HorizontalStackLayout>(NavigationPage.GetTitleView(page));
        Assert.Equal(Colors.White, Assert.IsType<Button>(bar.Children[0]).TextColor);
        Assert.Equal(Colors.White, Assert.IsType<Label>(bar.Children[1]).TextColor);
    }

    [Fact]
    public async Task The_standard_back_button_stays_and_asks_the_guard()
    {
        var canLeave = false;
        var asked = 0;
        var root = new ContentPage();
        var page = new ContentPage();
        var navigation = new HonuNavigationPage(root);
        await navigation.PushAsync(page, animated: false);
        new NavigationPageHost().AttachBackGuard(page, () =>
        {
            asked++;
            return ValueTask.FromResult(canLeave);
        });

        Assert.Null(NavigationPage.GetTitleView(page));
        Assert.True(NavigationPage.GetHasBackButton(page));

        // The button in the bar and the Android back button both end up here.
        Assert.True(navigation.SendBackButtonPressed());
        Assert.Same(page, navigation.CurrentPage);

        canLeave = true;
        Assert.True(navigation.SendBackButtonPressed());
        Assert.Same(root, navigation.CurrentPage);
        Assert.Equal(2, asked);
    }
}
