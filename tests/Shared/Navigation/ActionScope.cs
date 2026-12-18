namespace Honu.Maui.Tests;

internal sealed class ActionScope(Action dispose) : IDisposable
{
    public void Dispose() => dispose();
}
