using System.Runtime.CompilerServices;

namespace Honu.Maui.Navigation;

/// <summary>
/// Back guards per page plus a suppression counter, shared by both hosts.
/// </summary>
internal sealed class BackGuardRegistry
{
    private readonly ConditionalWeakTable<Page, Func<ValueTask<bool>>> _guards = new();
    private int _suppressed;

    public bool IsSuppressed => Volatile.Read(ref _suppressed) > 0;

    public void Set(Page page, Func<ValueTask<bool>> canLeave) => _guards.AddOrUpdate(page, canLeave);

    public bool TryGet(Page page, out Func<ValueTask<bool>>? canLeave) => _guards.TryGetValue(page, out canLeave);

    public IDisposable Suppress()
    {
        Interlocked.Increment(ref _suppressed);
        return new BackGuardSuppression(this);
    }

    internal void Resume() => Interlocked.Decrement(ref _suppressed);
}
