using DevExpress.Xpo;

namespace Honu.Maui.EntityFlow.Xpo;

/// <summary>
/// XPO store. Lists read through one unit of work that is recreated when the list reloads;
/// each edit session gets its own unit of work and re-fetches the entity by key in it.
/// </summary>
public class XpoEntityStore<TEntity> : IEntityStore<TEntity>, IDisposable
    where TEntity : class, IModelEntity
{
    private UnitOfWork? _listUnitOfWork;

    /// <summary>
    /// Creates the store.
    /// </summary>
    public XpoEntityStore(Func<UnitOfWork> unitOfWorkFactory, XpoQueryOptions<TEntity> queryOptions)
    {
        ArgumentNullException.ThrowIfNull(unitOfWorkFactory);
        ArgumentNullException.ThrowIfNull(queryOptions);
        UnitOfWorkFactory = unitOfWorkFactory;
        QueryOptions = queryOptions;
    }

    /// <summary>
    /// Creates units of work.
    /// </summary>
    protected Func<UnitOfWork> UnitOfWorkFactory { get; }

    /// <summary>
    /// Query translation.
    /// </summary>
    protected XpoQueryOptions<TEntity> QueryOptions { get; }

    /// <inheritdoc />
    public IReadOnlyList<SortOption> SortOptions => QueryOptions.SortOptions;

    /// <inheritdoc />
    public virtual async Task<EntityPage<TEntity>> QueryAsync(EntityQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (query.Skip == 0 || _listUnitOfWork is null)
        {
            _listUnitOfWork?.Dispose();
            _listUnitOfWork = UnitOfWorkFactory();
        }

        var source = CreateQuery(_listUnitOfWork, query);
        var items = await QueryOptions.Apply(source, query with { Take = query.Take + 1 }).ToListAsync(cancellationToken).ConfigureAwait(true);
        var hasMore = items.Count > query.Take;

        if (hasMore)
        {
            items.RemoveAt(items.Count - 1);
        }

        long? total = query.Skip == 0
            ? await QueryOptions.ApplyFilters(source, query).CountAsync(cancellationToken).ConfigureAwait(true)
            : null;

        return new EntityPage<TEntity>(items, hasMore, total);
    }

    /// <summary>
    /// The base query; override to add criteria the options cannot express.
    /// </summary>
    protected virtual IQueryable<TEntity> CreateQuery(UnitOfWork unitOfWork, EntityQuery query) => unitOfWork.Query<TEntity>();

    /// <inheritdoc />
    public virtual Task<IEntityEditSession<TEntity>> BeginEditAsync(IEditContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        var unitOfWork = UnitOfWorkFactory();

        try
        {
            var isNew = context.IsNew || context.Model is null;
            var entity = isNew
                ? CreateEntity(unitOfWork)
                : GetInUnitOfWork(unitOfWork, (TEntity)context.Model!)
                    ?? throw new InvalidOperationException($"{typeof(TEntity).Name} no longer exists.");

            return Task.FromResult<IEntityEditSession<TEntity>>(new XpoEditSession<TEntity>(unitOfWork, entity, isNew));
        }
        catch
        {
            unitOfWork.Dispose();
            throw;
        }
    }

    /// <inheritdoc />
    public virtual Task<TEntity?> ReloadAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        _listUnitOfWork ??= UnitOfWorkFactory();
        return Task.FromResult(GetInUnitOfWork(_listUnitOfWork, entity));
    }

    /// <summary>
    /// Creates a new entity in <paramref name="unitOfWork"/> (<c>new TEntity(session)</c>).
    /// </summary>
    protected virtual TEntity CreateEntity(UnitOfWork unitOfWork) => (TEntity)Activator.CreateInstance(typeof(TEntity), unitOfWork)!;

    /// <summary>
    /// Fetches <paramref name="entity"/> by key in <paramref name="unitOfWork"/>.
    /// </summary>
    protected virtual TEntity? GetInUnitOfWork(UnitOfWork unitOfWork, TEntity entity)
        => unitOfWork.GetObjectByKey<TEntity>(unitOfWork.GetKeyValue(entity), true);

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <summary>
    /// Disposes the list unit of work.
    /// </summary>
    protected virtual void Dispose(bool disposing)
    {
        if (disposing)
        {
            _listUnitOfWork?.Dispose();
            _listUnitOfWork = null;
        }
    }
}
