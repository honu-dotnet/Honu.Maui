using Honu.Maui.Navigation;

namespace Honu.Maui.Tests;

internal sealed class RecordingInterceptor(List<string> log, string name, int order) : IPageNavigationInterceptor
{
    public int Order => order;

    public ValueTask OnBeforePushAsync(Page page, NavigationContext context)
    {
        log.Add($"{name}:before:{context.IsForResult}");
        return ValueTask.CompletedTask;
    }

    public ValueTask OnAfterPushAsync(Page page, NavigationContext context)
    {
        log.Add($"{name}:after");
        return ValueTask.CompletedTask;
    }
}
