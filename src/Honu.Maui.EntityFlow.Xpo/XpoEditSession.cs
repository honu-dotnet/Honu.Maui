using DevExpress.Xpo;

namespace Honu.Maui.EntityFlow.Xpo;

/// <summary>
/// Edit session over its own <see cref="DevExpress.Xpo.UnitOfWork"/>.
/// </summary>
public sealed class XpoEditSession<TEntity> : IEntityEditSession<TEntity>
    where TEntity : class, IModelEntity
{
    /// <summary>
    /// Creates the session; it owns <paramref name="unitOfWork"/>.
    /// </summary>
    public XpoEditSession(UnitOfWork unitOfWork, TEntity entity, bool isNew)
    {
        UnitOfWork = unitOfWork;
        Entity = entity;
        IsNew = isNew;
    }

    /// <summary>
    /// The unit of work holding <see cref="Entity"/>.
    /// </summary>
    public UnitOfWork UnitOfWork { get; }

    /// <inheritdoc />
    public TEntity Entity { get; }

    /// <inheritdoc />
    public bool IsNew { get; }

    /// <inheritdoc />
    public Task SaveAsync(CancellationToken cancellationToken = default) => UnitOfWork.CommitChangesAsync(cancellationToken);

    /// <inheritdoc />
    public Task DiscardAsync(CancellationToken cancellationToken = default)
    {
        UnitOfWork.DropChanges();
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync()
    {
        UnitOfWork.Dispose();
        return ValueTask.CompletedTask;
    }
}
