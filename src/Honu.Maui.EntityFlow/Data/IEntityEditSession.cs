namespace Honu.Maui.EntityFlow;

/// <summary>
/// A unit of work around one entity: XPO UnitOfWork, EF DbContext or a change-tracked OData DTO.
/// </summary>
public interface IEntityEditSession<TEntity> : IAsyncDisposable
    where TEntity : class, IModelEntity
{
    /// <summary>
    /// The entity bound to this session; replaced by the saved instance after <see cref="SaveAsync"/> where the store returns one.
    /// </summary>
    TEntity Entity { get; }

    /// <summary>
    /// Whether the session created a new entity.
    /// </summary>
    bool IsNew { get; }

    /// <summary>
    /// Persists the entity.
    /// </summary>
    Task SaveAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Throws away pending changes.
    /// </summary>
    Task DiscardAsync(CancellationToken cancellationToken = default);
}
