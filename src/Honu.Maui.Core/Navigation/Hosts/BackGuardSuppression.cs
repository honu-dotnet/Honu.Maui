namespace Honu.Maui.Navigation;

/// <summary>
/// Suspends the guards of a <see cref="BackGuardRegistry"/> until disposed.
/// </summary>
internal sealed class BackGuardSuppression(BackGuardRegistry owner) : IDisposable
{
    private int _disposed;

    public void Dispose()
    {
        if (Interlocked.Exchange(ref _disposed, 1) == 0)
        {
            owner.Resume();
        }
    }
}
