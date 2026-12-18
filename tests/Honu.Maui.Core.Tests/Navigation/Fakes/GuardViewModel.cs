using Honu.Maui.Navigation;

namespace Honu.Maui.Tests;

internal sealed class GuardViewModel(bool allow) : IBackNavigationGuard
{
    public ValueTask<bool> CanLeaveAsync() => ValueTask.FromResult(allow);
}
