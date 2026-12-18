namespace Honu.Maui.Tests;

internal sealed class DispatcherTimerStub : IDispatcherTimer
{
    public TimeSpan Interval { get; set; }

    public bool IsRepeating { get; set; }

    public bool IsRunning { get; private set; }

    public event EventHandler? Tick;

    public void Start() => IsRunning = true;

    public void Stop() => IsRunning = false;

    public void FireTick() => Tick?.Invoke(this, EventArgs.Empty);
}
