namespace Honu.Maui.EntityFlow;

/// <summary>
/// <see cref="EntityQueryOptions{TEntity, TQuery, TSelf}"/> over <see cref="IQueryable{T}"/>, used by the
/// XPO and EF adapters and by in-memory stores. Adds paging with <c>Skip</c>/<c>Take</c>.
/// </summary>
public abstract class QueryableQueryOptions<TEntity, TSelf> : EntityQueryOptions<TEntity, IQueryable<TEntity>, TSelf>
    where TEntity : class, IModelEntity
    where TSelf : QueryableQueryOptions<TEntity, TSelf>
{
    /// <summary>
    /// Applies filters, sort and paging.
    /// </summary>
    public IQueryable<TEntity> Apply(IQueryable<TEntity> source, EntityQuery query)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(query);
        return ApplySort(ApplyFilters(source, query), query.SortKey).Skip(query.Skip).Take(query.Take);
    }
}
