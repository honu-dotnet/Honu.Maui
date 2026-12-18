using Honu.Maui.Navigation;

namespace Honu.Maui.Tests;

public class ShellRouteTests
{
    [Fact]
    public async Task A_route_page_gets_toolbar_items_of_interceptors_and_its_lifecycle()
    {
        var viewModel = new LifecycleViewModel();
        var page = new ContentPage { BindingContext = viewModel };
        Routing.RegisterRoute("details", new SinglePageRouteFactory(page));

        var shell = new Shell { Items = { new ShellContent { Route = "home", Content = new ContentPage() } } };
        _ = new SingleWindowApplication(shell);
        ((IPageController)shell).SendAppearing();

        var service = new NavigationService(new ShellHost(), [new HelpInterceptor()]);
        await service.GoToAsync("details");

        Assert.Equal("Help", Assert.Single(page.ToolbarItems).Text);
        Assert.Equal(1, viewModel.AppearingCount);
    }

    [Fact]
    public async Task Destroying_the_window_does_not_need_the_shell()
    {
        var page = new ContentPage();
        var shell = new Shell { Items = { new ShellContent { Route = "home", Content = page } } };
        _ = new SingleWindowApplication(shell);
        var service = new NavigationService(new ShellHost(), []);
        await service.PrepareRootPageAsync(page);
        ((IShellContentController)shell.CurrentItem.CurrentItem.CurrentItem).GetOrCreateContent();

        Application.Current = null;

        service.CheckRemoved(page);
    }

    [Fact]
    public async Task Root_page_of_a_tab_is_the_current_page()
    {
        var page = new ContentPage();
        var shell = new Shell { Items = { new ShellContent { Route = "home", Content = page } } };
        _ = new SingleWindowApplication(shell);
        ((IPageController)shell).SendAppearing();
        ((IShellContentController)shell.CurrentItem.CurrentItem.CurrentItem).GetOrCreateContent();

        var service = new NavigationService(new ShellHost(), []);
        Assert.Same(page, service.CurrentPage);

        var next = new ContentPage();
        await service.PushAsync(next);
        Assert.Same(next, service.CurrentPage);
    }
}
