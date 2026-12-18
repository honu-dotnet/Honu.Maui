namespace Honu.Maui.EntityFlow;

/// <summary>
/// Offline copies of entities a store has loaded, read back when the data source cannot be reached.
/// Registered as a singleton (stores are transient). Implementations swallow and log storage failures:
/// the cache must never break an online load. Call <see cref="ClearAsync"/> when the user signs out.
/// </summary>
public interface IEntityCache
{
    /// <summary>
    /// Stores a copy of <paramref name="entity"/> under <paramref name="entitySet"/> and <paramref name="key"/>.
    /// </summary>
    ValueTask PutAsync<TEntity>(string entitySet, object key, TEntity entity, CancellationToken cancellationToken = default)
        where TEntity : class;

    /// <summary>
    /// Returns a fresh copy of the cached entity, or null when there is none (or it is too old or unreadable).
    /// </summary>
    ValueTask<CachedEntity<TEntity>?> TryGetAsync<TEntity>(string entitySet, object key, CancellationToken cancellationToken = default)
        where TEntity : class;

    /// <summary>
    /// Removes the entity, e.g. after the data source reported it no longer exists.
    /// </summary>
    ValueTask RemoveAsync(string entitySet, object key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Cached entities of <paramref name="entitySet"/>, most recently used first.
    /// </summary>
    Task<IReadOnlyList<CachedEntity<TEntity>>> ListRecentAsync<TEntity>(string entitySet, CancellationToken cancellationToken = default)
        where TEntity : class;

    /// <summary>
    /// Deletes everything, e.g. when the user signs out.
    /// </summary>
    ValueTask ClearAsync(CancellationToken cancellationToken = default);
}
