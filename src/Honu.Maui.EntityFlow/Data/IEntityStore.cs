namespace Honu.Maui.EntityFlow;

/// <summary>
/// Data access for one entity type, implemented by the persistence adapters (XPO, EF, OData).
/// Register stores as transient: each view model gets its own instance and disposes it when the store
/// implements <see cref="IDisposable"/> or <see cref="IAsyncDisposable"/>.
/// </summary>
public interface IEntityStore<TEntity>
    where TEntity : class, IModelEntity
{
    /// <summary>
    /// Sort options the store can apply; the first one is the default.
    /// </summary>
    IReadOnlyList<SortOption> SortOptions { get; }

    /// <summary>
    /// Returns one page of entities matching <paramref name="query"/>.
    /// </summary>
    Task<EntityPage<TEntity>> QueryAsync(EntityQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// Opens a session on a new or existing entity; detail view models use it read-only.
    /// </summary>
    Task<IEntityEditSession<TEntity>> BeginEditAsync(IEditContext context, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fetches the current state of <paramref name="entity"/>; null when it no longer exists.
    /// </summary>
    Task<TEntity?> ReloadAsync(TEntity entity, CancellationToken cancellationToken = default);
}
