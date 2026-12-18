namespace Honu.Maui.Tests;

/// <summary>
/// Shell route that always returns the given page.
/// </summary>
internal sealed class SinglePageRouteFactory(Page page) : RouteFactory
{
    public override Element GetOrCreate() => page;

    public override Element GetOrCreate(IServiceProvider services) => page;
}
