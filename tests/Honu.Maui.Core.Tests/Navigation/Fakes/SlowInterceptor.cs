using Honu.Maui.Navigation;

namespace Honu.Maui.Tests;

internal sealed class SlowInterceptor(Task gate) : IPageNavigationInterceptor
{
    public async ValueTask OnBeforePushAsync(Page page, NavigationContext context) => await gate;
}
