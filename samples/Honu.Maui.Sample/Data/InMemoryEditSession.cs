using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// One edit of <see cref="InMemoryEntityStore{TEntity}"/>: holds a copy and writes it back on save.
/// </summary>
internal sealed class InMemoryEditSession<TEntity>(InMemoryEntityStore<TEntity> store, TEntity entity) : IEntityEditSession<TEntity>
    where TEntity : class, IModelEntity, IIntIdentifiedObject, ICopyable<TEntity>, new()
{
    public TEntity Entity { get; } = entity;

    public bool IsNew { get; } = entity.IsNewObject;

    public Task SaveAsync(CancellationToken cancellationToken = default) => store.SaveAsync(Entity, cancellationToken);

    public Task DiscardAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
