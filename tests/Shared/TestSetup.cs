using System.Runtime.CompilerServices;

// MAUI keeps static, non-thread-safe caches; everything here is fast, so run serially.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Honu.Maui.Tests;

internal static class TestSetup
{
    [ModuleInitializer]
    internal static void Initialize() => DispatcherProvider.SetCurrent(new DispatcherProviderStub());
}
