using Honu.Maui.Toolbar;

namespace Honu.Maui.Tests;

public class ToolbarTests
{
    private static IEnumerable<string?> Ids(Page page) => page.ToolbarItems.Select(ToolbarItemIdentity.GetIdentifier);

    [Fact]
    public async Task Register_and_refresh_creates_item()
    {
        var page = new ContentPage { BindingContext = new ToolbarViewModel() };
        page.CreateToolbarItem("save").UseText("Save").UseAutomationId("SaveId").Register();

        await page.RefreshToolbarAsync();

        var item = Assert.Single(page.ToolbarItems);
        Assert.Equal("Save", item.Text);
        Assert.Equal("SaveId", item.AutomationId);
        Assert.Equal("save", ToolbarItemIdentity.GetIdentifier(item));
    }

    [Fact]
    public async Task Registering_same_identifier_replaces_definition()
    {
        var page = new ContentPage();
        page.CreateToolbarItem("a").UseText("first").Register();
        page.CreateToolbarItem("a").UseText("second").Register();

        await page.RefreshToolbarAsync();

        Assert.Single(page.GetToolbarDefinitions());
        Assert.Equal("second", Assert.Single(page.ToolbarItems).Text);
    }

    [Fact]
    public async Task UseBinding_binds_every_rebuilt_item()
    {
        var page = new ContentPage { Title = "first" };
        page.BindingContext = page;
        page.CreateToolbarItem("compiled").UseBinding(MenuItem.TextProperty, () => Binding.Create(static (ContentPage p) => p.Title)).Register();
        page.CreateToolbarItem("path").UseBinding(MenuItem.TextProperty, nameof(Page.Title)).Register();

        await page.RefreshToolbarAsync();
        Assert.Equal(["first", "first"], page.ToolbarItems.Select(i => i.Text));

        await page.RefreshToolbarAsync();
        page.Title = "second";
        Assert.Equal(["second", "second"], page.ToolbarItems.Select(i => i.Text));
    }

    [Fact]
    public async Task Visibility_evaluator_hides_item_and_wrong_context_hides_too()
    {
        var vm = new ToolbarViewModel { CanSave = false };
        var page = new ContentPage { BindingContext = vm };
        page.CreateToolbarItem("save").UseText("Save").UseVisibilityEvaluator<ToolbarViewModel>(v => v.CanSave).Register();

        await page.RefreshToolbarAsync();
        Assert.Empty(page.ToolbarItems);

        page.BindingContext = "not a vm";
        await page.RefreshToolbarAsync();
        Assert.Empty(page.ToolbarItems);
    }

    [Fact]
    public async Task Property_change_rebuilds_while_visible_only()
    {
        var vm = new ToolbarViewModel { CanSave = false };
        var page = new ContentPage { BindingContext = vm };
        page.CreateToolbarItem("save").UseText("Save").UseVisibilityEvaluator<ToolbarViewModel>(v => v.CanSave).Register();
        await page.RefreshToolbarAsync();

        vm.CanSave = true;
        Assert.Empty(page.ToolbarItems); // not visible: waits for Appearing

        ToolbarController.GetOrCreate(page).MarkVisible(true);
        vm.CanSave = false;
        vm.CanSave = true;
        await Task.Delay(50);

        Assert.Equal(["save"], Ids(page));
    }

    [Fact]
    public async Task Icon_replaces_text_on_primary_but_not_on_secondary()
    {
        var page = new ContentPage();
        var icon = new FontImageSource { Glyph = "x" };
        page.CreateToolbarItem("p").UseText("P").UseIcon(icon).Register();
        page.CreateToolbarItem("s").UseText("S").UseIcon(icon).UseOrder(ToolbarItemOrder.Secondary).Register();

        await page.RefreshToolbarAsync();

        var primary = page.ToolbarItems.Single(i => ToolbarItemIdentity.GetIdentifier(i) == "p");
        var secondary = page.ToolbarItems.Single(i => ToolbarItemIdentity.GetIdentifier(i) == "s");
        Assert.Null(primary.Text);
        Assert.Same(icon, primary.IconImageSource);
        Assert.Equal("S", secondary.Text);
        Assert.Null(secondary.IconImageSource);
    }

    [Fact]
    public async Task Context_command_runs_against_current_binding_context()
    {
        var vm = new ToolbarViewModel();
        var page = new ContentPage { BindingContext = vm };
        page.CreateToolbarItem("save").UseText("Save").UseCommand<ToolbarViewModel>(v => v.SaveAsync()).Register();
        await page.RefreshToolbarAsync();

        page.ToolbarItems[0].Command.Execute(null);

        Assert.Equal(1, vm.Saved);
    }

    [Fact]
    public async Task Rebuild_keeps_items_not_created_by_honu_and_remove_works()
    {
        var page = new ContentPage();
        var own = new ToolbarItem { Text = "xaml" };
        page.ToolbarItems.Add(own);
        page.CreateToolbarItem("a").UseText("A").Register();

        await page.RefreshToolbarAsync();
        await page.RefreshToolbarAsync();
        Assert.Equal(2, page.ToolbarItems.Count);

        Assert.True(page.RemoveToolbarItem("a"));
        await page.RefreshToolbarAsync();
        Assert.Same(own, Assert.Single(page.ToolbarItems));
    }

    [Fact]
    public async Task Icon_evaluator_follows_context()
    {
        var vm = new ToolbarViewModel { CanSave = true };
        var on = new FontImageSource { Glyph = "on" };
        var off = new FontImageSource { Glyph = "off" };
        var page = new ContentPage { BindingContext = vm };
        page.CreateToolbarItem("f").UseIconEvaluator<ToolbarViewModel>(v => v.CanSave ? on : off).Register();

        await page.RefreshToolbarAsync();
        Assert.Same(on, page.ToolbarItems[0].IconImageSource);

        vm.CanSave = false;
        await page.RefreshToolbarAsync();
        Assert.Same(off, page.ToolbarItems[0].IconImageSource);
    }
}
