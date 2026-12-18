using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// A hand-written <see cref="IEntityStore{TEntity}"/> over a list. Reads and edit sessions work on copies,
/// so an edit reaches the "database" only when it is saved, as with a unit of work or a DbContext.
/// A delay makes infinite scrolling visible, and a longer one the wait form while saving.
/// </summary>
public sealed class InMemoryEntityStore<TEntity>(List<TEntity> rows, InMemoryQueryOptions<TEntity> options) : IEntityStore<TEntity>
    where TEntity : class, IModelEntity, IIntIdentifiedObject, ICopyable<TEntity>, new()
{
    private static readonly TimeSpan QueryLatency = TimeSpan.FromMilliseconds(250);
    private static readonly TimeSpan SaveLatency = TimeSpan.FromSeconds(1);

    public IReadOnlyList<SortOption> SortOptions => options.SortOptions;

    public async Task<EntityPage<TEntity>> QueryAsync(EntityQuery query, CancellationToken cancellationToken = default)
    {
        await Task.Delay(QueryLatency, cancellationToken).ConfigureAwait(true);

        lock (rows)
        {
            var source = rows.AsQueryable();
            var total = options.ApplyFilters(source, query).Count();
            var items = options.Apply(source, query).Select(r => r.Copy()).ToList();
            return new EntityPage<TEntity>(items, query.Skip + items.Count < total, total);
        }
    }

    public async Task<IEntityEditSession<TEntity>> BeginEditAsync(IEditContext context, CancellationToken cancellationToken = default)
    {
        if (context.IsNew || context.Model is not TEntity existing)
        {
            return new InMemoryEditSession<TEntity>(this, new TEntity());
        }

        var entity = await ReloadAsync(existing, cancellationToken).ConfigureAwait(true)
            ?? throw new InvalidOperationException($"{typeof(TEntity).Name} {existing.Id} no longer exists.");
        return new InMemoryEditSession<TEntity>(this, entity);
    }

    public Task<TEntity?> ReloadAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        lock (rows)
        {
            return Task.FromResult(rows.SingleOrDefault(r => r.Id == entity.Id)?.Copy());
        }
    }

    internal async Task SaveAsync(TEntity entity, CancellationToken cancellationToken)
    {
        await Task.Delay(SaveLatency, cancellationToken).ConfigureAwait(true);

        lock (rows)
        {
            if (entity.IsNewObject)
            {
                entity.SetId(rows.Count == 0 ? 1 : rows.Max(r => r.Id) + 1);
                rows.Add(entity.Copy());
            }
            else
            {
                rows[rows.FindIndex(r => r.Id == entity.Id)] = entity.Copy();
            }
        }
    }
}
