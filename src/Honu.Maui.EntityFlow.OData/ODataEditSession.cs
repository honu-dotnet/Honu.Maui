using PanoramicData.OData.Client;

namespace Honu.Maui.EntityFlow.OData;

/// <summary>
/// Edit session over a client-side copy: save POSTs a new entity or PATCHes the whole entity,
/// then re-reads it from the service. The PATCH body carries null values of simple properties too
/// (<see cref="ODataPatchBody"/>), so a cleared value or foreign key is saved.
/// When only the re-read fails, the save has succeeded and the session keeps the entity it has.
/// </summary>
public sealed class ODataEditSession<TEntity> : IEntityEditSession<TEntity>, ICachedEntitySession
    where TEntity : class, IModelEntity
{
    private readonly ODataEntityStore<TEntity> _store;

    internal ODataEditSession(ODataEntityStore<TEntity> store, ODataClient client, ODataQueryOptions<TEntity> queryOptions, TEntity entity, bool isNew, DateTimeOffset? cachedAt)
    {
        _store = store;
        Client = client;
        QueryOptions = queryOptions;
        Entity = entity;
        IsNew = isNew;
        CachedAt = cachedAt;
    }

    /// <summary>
    /// The OData client.
    /// </summary>
    public ODataClient Client { get; }

    /// <summary>
    /// Entity set, key and connectivity settings.
    /// </summary>
    public ODataQueryOptions<TEntity> QueryOptions { get; }

    /// <inheritdoc />
    public TEntity Entity { get; private set; }

    /// <inheritdoc />
    public bool IsNew { get; }

    /// <inheritdoc />
    public DateTimeOffset? CachedAt { get; }

    /// <inheritdoc />
    public async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        if (CachedAt is not null)
        {
            throw new EntityStoreOfflineException($"{typeof(TEntity).Name} was opened from the offline cache and cannot be saved.");
        }

        _store.EnsureOnline();

        if (Entity.IsNewObject)
        {
            Entity = await Client.CreateAsync(QueryOptions.EntitySetName, Entity, null, cancellationToken).ConfigureAwait(true);
        }
        else
        {
            await Client.UpdateAsync<TEntity>(QueryOptions.EntitySetName, QueryOptions.KeySelector(Entity), ODataPatchBody.Create(Entity), null, cancellationToken).ConfigureAwait(true);
        }

        Entity = await _store.ReloadSavedAsync(Entity, cancellationToken).ConfigureAwait(true);
    }

    /// <inheritdoc />
    public Task DiscardAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

    /// <inheritdoc />
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
