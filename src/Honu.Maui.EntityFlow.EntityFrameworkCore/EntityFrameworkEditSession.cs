using Microsoft.EntityFrameworkCore;

namespace Honu.Maui.EntityFlow.EntityFrameworkCore;

/// <summary>
/// Edit session over its own <typeparamref name="TContext"/> from <see cref="IDbContextFactory{TContext}"/>.
/// </summary>
public sealed class EntityFrameworkEditSession<TContext, TEntity> : IEntityEditSession<TEntity>
    where TContext : DbContext
    where TEntity : class, IModelEntity
{
    /// <summary>
    /// Creates the session; it owns <paramref name="context"/>.
    /// </summary>
    public EntityFrameworkEditSession(TContext context, TEntity entity, bool isNew)
    {
        Context = context;
        Entity = entity;
        IsNew = isNew;
    }

    /// <summary>
    /// The context tracking <see cref="Entity"/>.
    /// </summary>
    public TContext Context { get; }

    /// <inheritdoc />
    public TEntity Entity { get; }

    /// <inheritdoc />
    public bool IsNew { get; }

    /// <inheritdoc />
    public Task SaveAsync(CancellationToken cancellationToken = default) => Context.SaveChangesAsync(cancellationToken);

    /// <inheritdoc />
    public Task DiscardAsync(CancellationToken cancellationToken = default)
    {
        Context.ChangeTracker.Clear();
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public ValueTask DisposeAsync() => Context.DisposeAsync();
}
