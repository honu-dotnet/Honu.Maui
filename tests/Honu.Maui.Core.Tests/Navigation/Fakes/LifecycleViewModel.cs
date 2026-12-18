using Honu.Maui.Navigation;

namespace Honu.Maui.Tests;

internal sealed class LifecycleViewModel : IPageLifecycleAware
{
    public int AppearingCount { get; private set; }

    public int DisappearingCount { get; private set; }

    public Task OnAppearingAsync()
    {
        AppearingCount++;
        return Task.CompletedTask;
    }

    public Task OnAppearedAsync() => Task.CompletedTask;

    public Task OnDisappearingAsync()
    {
        DisappearingCount++;
        return Task.CompletedTask;
    }

    public Task OnLoadedAsync() => Task.CompletedTask;

    public Task OnUnloadedAsync() => Task.CompletedTask;

    public Task OnDestroyedAsync() => Task.CompletedTask;
}
