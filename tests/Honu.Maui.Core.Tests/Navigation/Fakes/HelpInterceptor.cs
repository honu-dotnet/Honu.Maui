using Honu.Maui.Navigation;
using Honu.Maui.Toolbar;

namespace Honu.Maui.Tests;

internal sealed class HelpInterceptor : IPageNavigationInterceptor
{
    public ValueTask OnBeforePushAsync(Page page, NavigationContext context)
    {
        page.CreateToolbarItem("help").UseText("Help").Register();
        return ValueTask.CompletedTask;
    }
}
