using Microsoft.EntityFrameworkCore;

namespace Honu.Maui.EntityFlow.EntityFrameworkCore;

/// <summary>
/// EF Core store. Lists read without tracking through a short-lived context; each edit session gets
/// its own context and re-fetches the entity by primary key.
/// </summary>
public class EntityFrameworkEntityStore<TContext, TEntity> : IEntityStore<TEntity>
    where TContext : DbContext
    where TEntity : class, IModelEntity
{
    /// <summary>
    /// Creates the store.
    /// </summary>
    public EntityFrameworkEntityStore(IDbContextFactory<TContext> contextFactory, EntityFrameworkQueryOptions<TEntity> queryOptions)
    {
        ArgumentNullException.ThrowIfNull(contextFactory);
        ArgumentNullException.ThrowIfNull(queryOptions);
        ContextFactory = contextFactory;
        QueryOptions = queryOptions;
    }

    /// <summary>
    /// Creates contexts.
    /// </summary>
    protected IDbContextFactory<TContext> ContextFactory { get; }

    /// <summary>
    /// Query translation.
    /// </summary>
    protected EntityFrameworkQueryOptions<TEntity> QueryOptions { get; }

    /// <inheritdoc />
    public IReadOnlyList<SortOption> SortOptions => QueryOptions.SortOptions;

    /// <inheritdoc />
    public virtual async Task<EntityPage<TEntity>> QueryAsync(EntityQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        await using var context = await ContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(true);

        var source = CreateQuery(context, query).AsNoTracking();
        var items = await QueryOptions.Apply(source, query with { Take = query.Take + 1 }).ToListAsync(cancellationToken).ConfigureAwait(true);
        var hasMore = items.Count > query.Take;

        if (hasMore)
        {
            items.RemoveAt(items.Count - 1);
        }

        long? total = query.Skip == 0
            ? await QueryOptions.ApplyFilters(source, query).LongCountAsync(cancellationToken).ConfigureAwait(true)
            : null;

        return new EntityPage<TEntity>(items, hasMore, total);
    }

    /// <summary>
    /// The base query; override to add <c>Include</c> or criteria the options cannot express.
    /// </summary>
    protected virtual IQueryable<TEntity> CreateQuery(TContext context, EntityQuery query) => context.Set<TEntity>();

    /// <inheritdoc />
    public virtual async Task<IEntityEditSession<TEntity>> BeginEditAsync(IEditContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        var dbContext = await ContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(true);

        try
        {
            TEntity entity;
            var isNew = context.IsNew || context.Model is null;

            if (isNew)
            {
                entity = CreateEntity();
                dbContext.Set<TEntity>().Add(entity);
            }
            else
            {
                entity = await FindAsync(dbContext, (TEntity)context.Model!, cancellationToken).ConfigureAwait(true)
                    ?? throw new InvalidOperationException($"{typeof(TEntity).Name} no longer exists.");
            }

            return new EntityFrameworkEditSession<TContext, TEntity>(dbContext, entity, isNew);
        }
        catch
        {
            await dbContext.DisposeAsync().ConfigureAwait(true);
            throw;
        }
    }

    /// <inheritdoc />
    public virtual async Task<TEntity?> ReloadAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        await using var context = await ContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(true);
        var reloaded = await FindAsync(context, entity, cancellationToken).ConfigureAwait(true);

        if (reloaded is not null)
        {
            context.Entry(reloaded).State = EntityState.Detached;
        }

        return reloaded;
    }

    /// <summary>
    /// Creates a new entity.
    /// </summary>
    protected virtual TEntity CreateEntity() => Activator.CreateInstance<TEntity>();

    /// <summary>
    /// Finds <paramref name="entity"/> by primary key in <paramref name="context"/>.
    /// </summary>
    protected virtual ValueTask<TEntity?> FindAsync(TContext context, TEntity entity, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        var key = context.Model.FindEntityType(typeof(TEntity))?.FindPrimaryKey()
            ?? throw new InvalidOperationException($"{typeof(TEntity).Name} has no primary key.");
        var values = key.Properties.Select(p => p.PropertyInfo?.GetValue(entity) ?? p.FieldInfo?.GetValue(entity)).ToArray();
        return context.Set<TEntity>().FindAsync(values, cancellationToken);
    }
}
