using System.Net;
using System.Net.Sockets;
using PanoramicData.OData.Client;
using PanoramicData.OData.Client.Exceptions;

namespace Honu.Maui.EntityFlow.OData;

/// <summary>
/// OData store on PanoramicData.OData.Client. Lists page with <c>$skip</c>/<c>$top</c> and
/// <c>$count</c>; an edit session works on a fresh copy read by key.
/// </summary>
/// <remarks>
/// With an <see cref="IEntityCache"/>, every entity read by key is copied to the cache. When the service
/// cannot be reached (see <see cref="IsConnectivityFailure"/>, or no answer within
/// <see cref="ODataQueryOptions{TEntity}.OfflineTimeout"/>), an existing entity is opened from the cache as a
/// read-only offline copy, and the first page of a list shows the cached entities
/// (<see cref="EntityPage{TEntity}.IsOfflineCopy"/>). For <see cref="ODataQueryOptions{TEntity}.OfflineRetryInterval"/>
/// afterwards, reads go straight to the cache.
/// </remarks>
public class ODataEntityStore<TEntity> : IEntityStore<TEntity>
    where TEntity : class, IModelEntity
{
    private readonly ServiceAvailability _availability;

    /// <summary>
    /// Creates the store.
    /// </summary>
    public ODataEntityStore(ODataClient client, ODataQueryOptions<TEntity> queryOptions)
        : this(client, queryOptions, null)
    {
    }

    /// <summary>
    /// Creates the store with an offline cache (null for none).
    /// </summary>
    public ODataEntityStore(ODataClient client, ODataQueryOptions<TEntity> queryOptions, IEntityCache? cache)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(queryOptions);
        Client = client;
        QueryOptions = queryOptions;
        Cache = queryOptions.OfflineCache ? cache : null;
        _availability = ServiceAvailability.For(client);
    }

    /// <summary>
    /// The OData client.
    /// </summary>
    protected ODataClient Client { get; }

    /// <summary>
    /// Query translation.
    /// </summary>
    protected ODataQueryOptions<TEntity> QueryOptions { get; }

    /// <summary>
    /// Offline copies; null when caching is off.
    /// </summary>
    protected IEntityCache? Cache { get; }

    /// <inheritdoc />
    public IReadOnlyList<SortOption> SortOptions => QueryOptions.SortOptions;

    /// <inheritdoc />
    public virtual async Task<EntityPage<TEntity>> QueryAsync(EntityQuery query, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);

        // Only a first page comes from the cache: later pages would mix cached entities into an online list.
        var fromCacheAllowed = Cache is not null && query.Skip == 0;
        if (fromCacheAllowed && IsServiceOffline && await QueryCacheAsync(query, cancellationToken).ConfigureAwait(true) is { Items.Count: > 0 } early)
        {
            return early;
        }

        try
        {
            var page = await WithOfflineTimeoutAsync(ct => QueryServiceAsync(query, ct), cancellationToken).ConfigureAwait(true);
            _availability.MarkOnline();
            return page;
        }
        catch (Exception ex) when (Cache is not null && IsConnectivityFailure(ex, cancellationToken))
        {
            MarkServiceOffline();
            if (fromCacheAllowed && await QueryCacheAsync(query, cancellationToken).ConfigureAwait(true) is { Items.Count: > 0 } offline)
            {
                return offline;
            }

            throw Unreachable(ex);
        }
    }

    /// <summary>
    /// Queries one page from the service.
    /// </summary>
    protected virtual async Task<EntityPage<TEntity>> QueryServiceAsync(EntityQuery query, CancellationToken cancellationToken)
    {
        EnsureOnline();

        var builder = QueryOptions.ApplySort(QueryOptions.ApplyFilters(Client.For<TEntity>(QueryOptions.EntitySetName), query), query.SortKey);
        builder = ConfigureQuery(builder.Skip(query.Skip).Top(query.Take).Count(query.Skip == 0), query);

        var response = await builder.GetAsync(cancellationToken).ConfigureAwait(true);
        var items = response.Value.ToList();
        long? total = response.Count;
        var hasMore = total is long count ? query.Skip + items.Count < count : items.Count == query.Take;

        return new EntityPage<TEntity>(items, hasMore, total);
    }

    /// <summary>
    /// The offline page: cached entities of the entity set, most recently used first, passed through
    /// <see cref="ODataQueryOptions{TEntity}.OfflineQuery"/>. All of them in one page.
    /// </summary>
    protected virtual async Task<EntityPage<TEntity>> QueryCacheAsync(EntityQuery query, CancellationToken cancellationToken)
    {
        var cached = await Cache!.ListRecentAsync<TEntity>(QueryOptions.EntitySetName, cancellationToken).ConfigureAwait(true);
        var entities = cached.Select(c => c.Entity);
        if (QueryOptions.OfflineQuery is { } apply)
        {
            entities = apply(entities, query);
        }

        var items = entities.ToList();
        return new EntityPage<TEntity>(items, false, items.Count, IsOfflineCopy: true);
    }

    /// <summary>
    /// Last chance to change the query, e.g. <c>Expand</c> or <c>Select</c>.
    /// </summary>
    protected virtual ODataQueryBuilder<TEntity> ConfigureQuery(ODataQueryBuilder<TEntity> builder, EntityQuery query) => builder;

    /// <inheritdoc />
    public virtual async Task<IEntityEditSession<TEntity>> BeginEditAsync(IEditContext context, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(context);
        var isNew = context.IsNew || context.Model is null;
        if (isNew)
        {
            return new ODataEditSession<TEntity>(this, Client, QueryOptions, CreateEntity(), true, null);
        }

        var model = (TEntity)context.Model!;
        var key = QueryOptions.KeySelector(model);
        if (Cache is not null && IsServiceOffline
            && await Cache.TryGetAsync<TEntity>(QueryOptions.EntitySetName, key, cancellationToken).ConfigureAwait(true) is { } early)
        {
            return new ODataEditSession<TEntity>(this, Client, QueryOptions, early.Entity, false, early.CachedAt);
        }

        TEntity? entity;
        DateTimeOffset? cachedAt = null;
        try
        {
            entity = await WithOfflineTimeoutAsync(ct => ReloadAsync(model, ct), cancellationToken).ConfigureAwait(true);
            _availability.MarkOnline();
        }
        catch (Exception ex) when (Cache is not null && IsConnectivityFailure(ex, cancellationToken))
        {
            MarkServiceOffline();
            var cached = await Cache.TryGetAsync<TEntity>(QueryOptions.EntitySetName, key, cancellationToken).ConfigureAwait(true);
            if (cached is null)
            {
                throw Unreachable(ex);
            }

            entity = cached.Entity;
            cachedAt = cached.CachedAt;
        }

        return new ODataEditSession<TEntity>(
            this,
            Client,
            QueryOptions,
            entity ?? throw new InvalidOperationException($"{typeof(TEntity).Name} no longer exists."),
            false,
            cachedAt);
    }

    /// <inheritdoc />
    /// <remarks>
    /// Always asks the service; the result is copied to the cache, or removed from it when the entity no longer exists.
    /// </remarks>
    public virtual async Task<TEntity?> ReloadAsync(TEntity entity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(entity);
        var key = QueryOptions.KeySelector(entity);
        var fresh = await FetchAsync(key, cancellationToken).ConfigureAwait(true);

        if (Cache is not null)
        {
            if (fresh is null)
            {
                await Cache.RemoveAsync(QueryOptions.EntitySetName, key, cancellationToken).ConfigureAwait(true);
            }
            else
            {
                await Cache.PutAsync(QueryOptions.EntitySetName, key, fresh, cancellationToken).ConfigureAwait(true);
            }
        }

        return fresh;
    }

    /// <summary>
    /// Re-reads an entity the service has just saved. A failure does not make the save fail: <paramref name="saved"/>
    /// is returned, and replaces the offline copy, which is older than the save.
    /// </summary>
    internal async Task<TEntity> ReloadSavedAsync(TEntity saved, CancellationToken cancellationToken)
    {
        try
        {
            return await ReloadAsync(saved, cancellationToken).ConfigureAwait(true) ?? saved;
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            if (Cache is not null)
            {
                await Cache.PutAsync(QueryOptions.EntitySetName, QueryOptions.KeySelector(saved), saved, cancellationToken).ConfigureAwait(true);
            }

            return saved;
        }
    }

    /// <summary>
    /// Reads the entity with <paramref name="key"/> from the service; null when it does not exist.
    /// </summary>
    protected virtual Task<TEntity?> FetchAsync(object key, CancellationToken cancellationToken)
    {
        EnsureOnline();
        return Client.GetByKeyOrDefaultAsync<TEntity, object>(key, Client.For<TEntity>(QueryOptions.EntitySetName), cancellationToken);
    }

    /// <summary>
    /// Creates a new entity.
    /// </summary>
    protected virtual TEntity CreateEntity() => Activator.CreateInstance<TEntity>();

    /// <summary>
    /// Clock of the offline retry interval.
    /// </summary>
    protected internal virtual DateTimeOffset UtcNow => DateTimeOffset.UtcNow;

    /// <summary>
    /// Whether the service was found unreachable less than <see cref="ODataQueryOptions{TEntity}.OfflineRetryInterval"/> ago.
    /// </summary>
    protected bool IsServiceOffline => QueryOptions.OfflineRetryInterval > TimeSpan.Zero && _availability.IsOffline(UtcNow);

    /// <summary>
    /// The error of a read that could not reach the service and has no offline copy: a readable message
    /// instead of e.g. "The operation was canceled." of a timeout; the original error is the inner exception.
    /// </summary>
    protected virtual Exception Unreachable(Exception exception)
        => new EntityStoreOfflineException("The service cannot be reached and no saved copy is available.", exception);

    private void MarkServiceOffline()
    {
        if (QueryOptions.OfflineRetryInterval > TimeSpan.Zero)
        {
            _availability.MarkOffline(UtcNow, QueryOptions.OfflineRetryInterval);
        }
    }

    /// <summary>
    /// Runs a read with <see cref="ODataQueryOptions{TEntity}.OfflineTimeout"/> when the offline cache is on.
    /// </summary>
    private async Task<T> WithOfflineTimeoutAsync<T>(Func<CancellationToken, Task<T>> read, CancellationToken cancellationToken)
    {
        if (Cache is null || QueryOptions.OfflineTimeout is not { } timeout)
        {
            return await read(cancellationToken).ConfigureAwait(true);
        }

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(timeout);
        return await read(timeoutCts.Token).ConfigureAwait(true);
    }

    /// <summary>
    /// Throws <see cref="EntityStoreOfflineException"/> when the device is offline and the connectivity check is on.
    /// </summary>
    protected internal virtual void EnsureOnline()
    {
        if (QueryOptions.CheckConnectivity && Connectivity.Current.NetworkAccess != NetworkAccess.Internet)
        {
            throw new EntityStoreOfflineException();
        }
    }

    /// <summary>
    /// Whether <paramref name="exception"/> means the service could not be reached (so an offline copy may be
    /// shown): no network, no response, a timeout, or a gateway error (502–504). Errors the service answered
    /// with, such as 401, 403 or 500, are not.
    /// </summary>
    protected internal virtual bool IsConnectivityFailure(Exception exception, CancellationToken cancellationToken)
    {
        for (var ex = exception; ex is not null; ex = ex.InnerException)
        {
            switch (ex)
            {
                case EntityStoreOfflineException or SocketException or IOException:
                    return true;
                case OperationCanceledException:
                    // A timeout, unless the caller cancelled.
                    return !cancellationToken.IsCancellationRequested;
                case HttpRequestException http when http.StatusCode is null || IsGatewayError(http.StatusCode.Value):
                    return true;
                case HttpRequestException:
                    return false;
                case ODataClientException { StatusCode: int status } when status != 0:
                    return IsGatewayError((HttpStatusCode)status);
                case WebException { Response: HttpWebResponse response }:
                    return IsGatewayError(response.StatusCode);
                case WebException:
                    // Android's AndroidMessageHandler reports a failed connect or a connect timeout this way.
                    return true;
                case var other when IsJavaIOException(other):
                    return true;
            }
        }

        return false;
    }

    /// <summary>
    /// Whether <paramref name="exception"/> is a <c>java.io.IOException</c> (connect, socket or unknown host
    /// errors on Android), found by type name so that the store does not depend on the Android bindings.
    /// </summary>
    private static bool IsJavaIOException(Exception exception)
    {
        for (var type = exception.GetType(); type is not null; type = type.BaseType)
        {
            if (type.FullName == "Java.IO.IOException")
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsGatewayError(HttpStatusCode status)
        => status is HttpStatusCode.RequestTimeout or HttpStatusCode.BadGateway or HttpStatusCode.ServiceUnavailable or HttpStatusCode.GatewayTimeout;
}
