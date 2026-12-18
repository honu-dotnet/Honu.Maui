namespace Honu.Maui.Tests;

internal sealed class DispatcherProviderStub : IDispatcherProvider
{
    private readonly DispatcherStub _dispatcher = new();

    public IDispatcher? GetForCurrentThread() => _dispatcher;
}
