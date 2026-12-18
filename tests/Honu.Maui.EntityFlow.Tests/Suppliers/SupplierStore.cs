using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

/// <summary>
/// Store for the contract tests; never queried.
/// </summary>
public sealed class SupplierStore(params SortOption[] sorts) : IEntityStore<Supplier>
{
    public IReadOnlyList<SortOption> SortOptions { get; } = sorts;

    public Task<EntityPage<Supplier>> QueryAsync(EntityQuery query, CancellationToken cancellationToken = default)
        => Task.FromResult(new EntityPage<Supplier>([], false, 0));

    public Task<IEntityEditSession<Supplier>> BeginEditAsync(IEditContext context, CancellationToken cancellationToken = default)
        => throw new NotSupportedException();

    public Task<Supplier?> ReloadAsync(Supplier entity, CancellationToken cancellationToken = default)
        => Task.FromResult<Supplier?>(entity);
}
