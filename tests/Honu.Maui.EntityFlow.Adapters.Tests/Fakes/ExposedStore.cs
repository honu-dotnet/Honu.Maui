using Honu.Maui.EntityFlow;
using Honu.Maui.EntityFlow.OData;
using PanoramicData.OData.Client;

namespace Honu.Maui.Tests;

internal sealed class ExposedStore(ODataClient client, ODataQueryOptions<Product> options, IEntityCache cache)
    : ODataEntityStore<Product>(client, options, cache)
{
    public bool Classify(Exception exception, CancellationToken cancellationToken) => IsConnectivityFailure(exception, cancellationToken);

    public DateTimeOffset Now { get; set; } = DateTimeOffset.UtcNow;

    protected override DateTimeOffset UtcNow => Now;
}
