namespace Honu.Maui.EntityFlow;

/// <summary>
/// Translation of <see cref="EntityQuery"/> onto a store's query type, shared by all adapters:
/// prefilter by code, search, filter object and sort, the first registered sort being the default.
/// <typeparamref name="TQuery"/> is what the store composes: <see cref="IQueryable{T}"/> for XPO
/// and EF (<see cref="QueryableQueryOptions{TEntity, TSelf}"/>), the OData client's query builder for OData.
/// Paging stays with the store.
/// </summary>
public abstract class EntityQueryOptions<TEntity, TQuery, TSelf>
    where TEntity : class, IModelEntity
    where TSelf : EntityQueryOptions<TEntity, TQuery, TSelf>
{
    private readonly List<(SortOption Option, Func<TQuery, TQuery> Apply)> _sorts = [];
    private readonly Dictionary<string, Func<TQuery, TQuery>> _preFilters = new(StringComparer.Ordinal);
    private Func<TQuery, string, TQuery>? _search;
    private Func<TQuery, IFilterObject, TQuery>? _filter;

    /// <summary>
    /// Registered sort options, the default first.
    /// </summary>
    public IReadOnlyList<SortOption> SortOptions => _sorts.Select(s => s.Option).ToList();

    /// <summary>
    /// Adds a sort option; the first one is the default.
    /// </summary>
    public TSelf AddSort(string key, string displayName, Func<TQuery, TQuery> apply)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(apply);
        _sorts.Add((new SortOption(key, displayName), apply));
        return (TSelf)this;
    }

    /// <summary>
    /// Sets the search translation; called only for non-empty search text.
    /// </summary>
    public TSelf UseSearch(Func<TQuery, string, TQuery> apply)
    {
        ArgumentNullException.ThrowIfNull(apply);
        _search = apply;
        return (TSelf)this;
    }

    /// <summary>
    /// Sets the filter-object translation; called only when a filter is set.
    /// </summary>
    public TSelf UseFilter(Func<TQuery, IFilterObject, TQuery> apply)
    {
        ArgumentNullException.ThrowIfNull(apply);
        _filter = apply;
        return (TSelf)this;
    }

    /// <summary>
    /// Adds a prefilter selected by <see cref="EntityQuery.PreFilterCode"/>.
    /// </summary>
    public TSelf AddPreFilter(string code, Func<TQuery, TQuery> apply)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        ArgumentNullException.ThrowIfNull(apply);
        _preFilters[code] = apply;
        return (TSelf)this;
    }

    /// <summary>
    /// Applies prefilter, search and filter (no sort, no paging), e.g. for counting.
    /// </summary>
    public TQuery ApplyFilters(TQuery source, EntityQuery query)
    {
        ArgumentNullException.ThrowIfNull(query);

        if (query.PreFilterCode is { Length: > 0 } code && _preFilters.TryGetValue(code, out var preFilter))
        {
            source = preFilter(source);
        }

        if (_search is not null && !string.IsNullOrWhiteSpace(query.SearchText))
        {
            source = _search(source, query.SearchText);
        }

        if (_filter is not null && query.Filter is not null)
        {
            source = _filter(source, query.Filter);
        }

        return source;
    }

    /// <summary>
    /// Applies the sort <paramref name="sortKey"/>, falling back to the default sort.
    /// </summary>
    public TQuery ApplySort(TQuery source, string? sortKey)
    {
        var sort = _sorts.FirstOrDefault(s => s.Option.Key == sortKey);
        sort = sort.Apply is null ? _sorts.FirstOrDefault() : sort;
        return sort.Apply is null ? source : sort.Apply(source);
    }
}
