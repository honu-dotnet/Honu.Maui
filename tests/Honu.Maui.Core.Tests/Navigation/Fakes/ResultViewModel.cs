using Honu.Maui.Navigation;

namespace Honu.Maui.Tests;

internal sealed class ResultViewModel : IAcceptsNavigationResult<string>, IPageLifecycleAware
{
    public INavigationResultHandle<string>? Handle { get; private set; }

    public int Destroyed { get; private set; }

    public void SetResultHandle(INavigationResultHandle<string> handle) => Handle = handle;

    public Task OnAppearingAsync() => Task.CompletedTask;

    public Task OnAppearedAsync() => Task.CompletedTask;

    public Task OnDisappearingAsync() => Task.CompletedTask;

    public Task OnLoadedAsync() => Task.CompletedTask;

    public Task OnUnloadedAsync() => Task.CompletedTask;

    public Task OnDestroyedAsync()
    {
        Destroyed++;
        return Task.CompletedTask;
    }
}
