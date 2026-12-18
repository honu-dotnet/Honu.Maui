namespace Honu.Maui.Tests;

/// <summary>
/// Outside an app host MAUI has no dispatcher, so bindable property changes throw. This stub runs
/// everything inline on the calling thread (same approach as the Wizard tests).
/// </summary>
internal sealed class DispatcherStub : IDispatcher
{
    public bool IsDispatchRequired => false;

    public bool Dispatch(Action action)
    {
        action();
        return true;
    }

    public bool DispatchDelayed(TimeSpan delay, Action action)
    {
        action();
        return true;
    }

    public IDispatcherTimer CreateTimer() => new DispatcherTimerStub();
}
