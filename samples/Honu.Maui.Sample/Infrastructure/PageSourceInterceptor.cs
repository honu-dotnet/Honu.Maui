using Honu.Maui.Navigation;
using Honu.Maui.Toolbar;

namespace Honu.Maui.Sample;

/// <summary>
/// Adds one toolbar action to every page of the app: "Page source" in the overflow menu names the classes
/// behind the page, so you know which file to open.
/// </summary>
public sealed class PageSourceInterceptor : IPageNavigationInterceptor
{
    public const string ItemId = "Sample.PageSource";

    public ValueTask OnBeforePushAsync(Page page, NavigationContext context)
    {
        page.CreateToolbarItem(ItemId)
            .UseText("Page source")
            .UseOrder(ToolbarItemOrder.Secondary)
            .UseCommand(new Command(async () => await page.DisplayAlertAsync("Page source", Describe(page), "OK")))
            .Register();
        return ValueTask.CompletedTask;
    }

    private static string Describe(Page page)
        => $"Page: {page.GetType().Name}\nView model: {page.BindingContext?.GetType().Name ?? "none"}";
}
