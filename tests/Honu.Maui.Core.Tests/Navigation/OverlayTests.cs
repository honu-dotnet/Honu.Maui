using Honu.Maui.Navigation;
using Honu.Maui.Toolbar;
using IOSPage = Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific.Page;
using UIModalPresentationStyle = Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific.UIModalPresentationStyle;

namespace Honu.Maui.Tests;

public class OverlayTests
{
    private readonly LifecycleViewModel _viewModel = new();
    private readonly ContentPage _page;
    private NavigationService _service = null!;

    public OverlayTests()
    {
        _page = new ContentPage { BindingContext = _viewModel };
        _page.CreateToolbarItem("help").UseText("Help").Register();
    }

    private static ContentPage CreatePopup()
    {
        var popup = new ContentPage();
        popup.SetValue(IOSPage.ModalPresentationStyleProperty, UIModalPresentationStyle.OverFullScreen);
        return popup;
    }

    private async Task ShowRootAsync(bool isShell = false)
    {
        Page root = isShell ? new Shell { Items = { new ShellContent { Route = "home", Content = _page } } } : new HonuNavigationPage(_page);
        _service = new NavigationService(isShell ? new ShellHost() : new NavigationPageHost(), []);

        await _service.PrepareRootPageAsync(_page);
        Application.Current = new SingleWindowApplication(root);
        if (root is Shell shell)
        {
            ((IShellContentController)shell.CurrentItem.CurrentItem.CurrentItem).GetOrCreateContent();
        }

        ((IPageController)root).SendAppearing();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task A_popup_does_not_leave_the_page(bool isShell)
    {
        await ShowRootAsync(isShell);

        await _page.Navigation.PushModalAsync(CreatePopup());
        Assert.Single(_page.ToolbarItems);
        Assert.Same(_page, _service.CurrentPage);

        await _page.Navigation.PopModalAsync();
        Assert.Single(_page.ToolbarItems);
        Assert.Equal(1, _viewModel.AppearingCount);
        Assert.Equal(0, _viewModel.DisappearingCount);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task An_ordinary_modal_page_leaves_the_page(bool isShell)
    {
        await ShowRootAsync(isShell);

        await _page.Navigation.PushModalAsync(new ContentPage());
        Assert.Empty(_page.ToolbarItems);

        await _page.Navigation.PopModalAsync();
        Assert.Equal(2, _viewModel.AppearingCount);
        Assert.Equal(1, _viewModel.DisappearingCount);
    }

    [Fact]
    public async Task Push_under_a_popup_leaves_the_page_once()
    {
        await ShowRootAsync();
        await _page.Navigation.PushModalAsync(CreatePopup());

        var next = new ContentPage();
        await _service.PushAsync(next);
        await _page.Navigation.PopModalAsync();

        Assert.Same(next, _service.CurrentPage);
        Assert.Empty(_page.ToolbarItems);
        Assert.Equal(1, _viewModel.AppearingCount);
        Assert.Equal(1, _viewModel.DisappearingCount);

        await _service.PopAsync();
        Assert.Equal(2, _viewModel.AppearingCount);
        Assert.Single(_page.ToolbarItems);
    }

    [Fact]
    public async Task Switching_the_tab_leaves_the_page()
    {
        await ShowRootAsync(isShell: true);
        var tabs = Shell.Current.CurrentItem;
        tabs.Items.Add(new ShellContent { Route = "other", Content = new ContentPage() });

        tabs.CurrentItem = tabs.Items[1];

        Assert.Equal(1, _viewModel.DisappearingCount);
        Assert.Empty(_page.ToolbarItems);
    }
}
