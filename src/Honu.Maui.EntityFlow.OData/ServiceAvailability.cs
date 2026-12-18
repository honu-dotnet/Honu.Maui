using System.Runtime.CompilerServices;
using PanoramicData.OData.Client;

namespace Honu.Maui.EntityFlow.OData;

/// <summary>
/// Whether the service behind an <see cref="ODataClient"/> was recently found unreachable. Stores are
/// transient, so this is kept per client (normally a singleton) and shared by every store on it.
/// </summary>
internal sealed class ServiceAvailability
{
    private static readonly ConditionalWeakTable<ODataClient, ServiceAvailability> ByClient = [];

    private long _offlineUntilTicks;

    public static ServiceAvailability For(ODataClient client) => ByClient.GetValue(client, _ => new ServiceAvailability());

    /// <summary>
    /// Whether reads should skip the service until the retry interval has passed.
    /// </summary>
    public bool IsOffline(DateTimeOffset now) => now.UtcTicks < Interlocked.Read(ref _offlineUntilTicks);

    public void MarkOffline(DateTimeOffset now, TimeSpan retryInterval)
        => Interlocked.Exchange(ref _offlineUntilTicks, (now + retryInterval).UtcTicks);

    public void MarkOnline() => Interlocked.Exchange(ref _offlineUntilTicks, 0);
}
