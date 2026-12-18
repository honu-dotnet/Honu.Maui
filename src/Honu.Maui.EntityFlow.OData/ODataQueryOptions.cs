using PanoramicData.OData.Client;

namespace Honu.Maui.EntityFlow.OData;

/// <summary>
/// How an OData store translates <see cref="EntityQuery"/>: the shared
/// <see cref="EntityQueryOptions{TEntity, TQuery, TSelf}"/> over the client's
/// <see cref="ODataQueryBuilder{T}"/>. Write the translations with the builder's typed
/// <c>Filter</c>/<c>OrderBy</c> expressions (values are encoded by the client); each <c>Filter</c> call is
/// combined with <c>and</c>. Raw <c>$filter</c>/<c>$orderby</c> strings are accepted as well.
/// </summary>
public sealed class ODataQueryOptions<TEntity> : EntityQueryOptions<TEntity, ODataQueryBuilder<TEntity>, ODataQueryOptions<TEntity>>
    where TEntity : class, IModelEntity
{
    /// <summary>
    /// Entity set name; default the entity type name.
    /// </summary>
    public string EntitySetName { get; private set; } = typeof(TEntity).Name;

    /// <summary>
    /// Key of an entity; default <see cref="IIntIdentifiedObject.Id"/>.
    /// </summary>
    public Func<TEntity, object> KeySelector { get; private set; } = DefaultKey;

    /// <summary>
    /// Check network access before each request. Default true.
    /// </summary>
    public bool CheckConnectivity { get; private set; } = true;

    /// <summary>
    /// Keep offline copies of loaded entities in the registered <see cref="IEntityCache"/> and show them when the
    /// service cannot be reached. Default true; has no effect without <c>UseHonuEntityCache</c>.
    /// </summary>
    public bool OfflineCache { get; private set; } = true;

    /// <summary>
    /// Turns the offline cache on or off for this entity type, e.g. off for sensitive data.
    /// </summary>
    public ODataQueryOptions<TEntity> UseOfflineCache(bool enabled)
    {
        OfflineCache = enabled;
        return this;
    }

    /// <summary>
    /// With the offline cache on, how long a read may take before the service counts as unreachable and the
    /// cached copies are shown instead. Default 15 s; null waits as long as the client does (its own
    /// timeout and retries, by default minutes).
    /// </summary>
    public TimeSpan? OfflineTimeout { get; private set; } = TimeSpan.FromSeconds(15);

    /// <summary>
    /// Sets <see cref="OfflineTimeout"/>.
    /// </summary>
    public ODataQueryOptions<TEntity> UseOfflineTimeout(TimeSpan? timeout)
    {
        if (timeout is { } value)
        {
            ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(value, TimeSpan.Zero, nameof(timeout));
        }

        OfflineTimeout = timeout;
        return this;
    }

    /// <summary>
    /// With the offline cache on, how long after the service was found unreachable reads go straight to the
    /// cache without asking the service again, so every page and detail does not wait for
    /// <see cref="OfflineTimeout"/>. Shared by all stores on the same client. Default 30 s; zero always asks.
    /// </summary>
    public TimeSpan OfflineRetryInterval { get; private set; } = TimeSpan.FromSeconds(30);

    /// <summary>
    /// Sets <see cref="OfflineRetryInterval"/>.
    /// </summary>
    public ODataQueryOptions<TEntity> UseOfflineRetryInterval(TimeSpan interval)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(interval, TimeSpan.Zero);
        OfflineRetryInterval = interval;
        return this;
    }

    /// <summary>
    /// How a list shown offline applies the query to the cached entities (most recently used first), e.g.
    /// the prefilter, search and sort in memory. Null (default) shows all cached entities of the entity set.
    /// </summary>
    public Func<IEnumerable<TEntity>, EntityQuery, IEnumerable<TEntity>>? OfflineQuery { get; private set; }

    /// <summary>
    /// Sets <see cref="OfflineQuery"/>.
    /// </summary>
    public ODataQueryOptions<TEntity> UseOfflineQuery(Func<IEnumerable<TEntity>, EntityQuery, IEnumerable<TEntity>>? apply)
    {
        OfflineQuery = apply;
        return this;
    }

    /// <summary>
    /// Sets the entity set name.
    /// </summary>
    public ODataQueryOptions<TEntity> UseEntitySet(string entitySetName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entitySetName);
        EntitySetName = entitySetName;
        return this;
    }

    /// <summary>
    /// Sets the key selector, for entities that do not implement <see cref="IIntIdentifiedObject"/>.
    /// </summary>
    public ODataQueryOptions<TEntity> UseKey(Func<TEntity, object> keySelector)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        KeySelector = keySelector;
        return this;
    }

    /// <summary>
    /// Turns the connectivity check on or off.
    /// </summary>
    public ODataQueryOptions<TEntity> UseConnectivityCheck(bool enabled)
    {
        CheckConnectivity = enabled;
        return this;
    }

    /// <summary>
    /// Adds a sort option with a raw <c>$orderby</c> clause, e.g. <c>"Name asc"</c>; the first is the default.
    /// </summary>
    public ODataQueryOptions<TEntity> AddSort(string key, string displayName, string orderBy)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(orderBy);
        return AddSort(key, displayName, q => q.OrderBy(orderBy));
    }

    /// <summary>
    /// Adds a prefilter with a raw <c>$filter</c> expression.
    /// </summary>
    public ODataQueryOptions<TEntity> AddPreFilter(string code, string filter)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filter);
        return AddPreFilter(code, q => q.Filter(filter));
    }

    /// <summary>
    /// Sets the search translation into a raw <c>$filter</c> expression (null or empty for none). The
    /// text is not encoded: prefer <c>UseSearch((q, text) =&gt; q.Filter(…))</c>, or escape it yourself.
    /// </summary>
    public ODataQueryOptions<TEntity> UseSearch(Func<string, string?> toFilter)
    {
        ArgumentNullException.ThrowIfNull(toFilter);
        return UseSearch((q, text) => toFilter(text) is { Length: > 0 } filter ? q.Filter(filter) : q);
    }

    /// <summary>
    /// Sets the filter-object translation into a raw <c>$filter</c> expression (null or empty for none).
    /// </summary>
    public ODataQueryOptions<TEntity> UseFilter(Func<IFilterObject, string?> toFilter)
    {
        ArgumentNullException.ThrowIfNull(toFilter);
        return UseFilter((q, f) => toFilter(f) is { Length: > 0 } filter ? q.Filter(filter) : q);
    }

    private static object DefaultKey(TEntity entity)
        => entity is IIntIdentifiedObject identified
            ? identified.Id
            : throw new InvalidOperationException($"{typeof(TEntity).Name} does not implement IIntIdentifiedObject; call UseKey.");
}
