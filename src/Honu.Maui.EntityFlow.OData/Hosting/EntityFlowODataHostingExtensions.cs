using Honu.Maui.EntityFlow;
using Honu.Maui.EntityFlow.OData;
using Microsoft.Extensions.DependencyInjection.Extensions;
using PanoramicData.OData.Client;

namespace Microsoft.Maui.Hosting;

/// <summary>
/// Registration of the OData adapter.
/// </summary>
public static class EntityFlowODataHostingExtensions
{
    /// <summary>
    /// Registers the <see cref="ODataClient"/> used by OData stores.
    /// </summary>
    public static MauiAppBuilder UseHonuEntityFlowOData(this MauiAppBuilder builder, Func<IServiceProvider, ODataClient> clientFactory)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(clientFactory);
        builder.Services.TryAddSingleton(clientFactory);
        return builder;
    }

    /// <summary>
    /// Registers a transient <see cref="IEntityStore{TEntity}"/> backed by <see cref="ODataEntityStore{TEntity}"/>.
    /// It keeps offline copies when an <see cref="IEntityCache"/> is registered (<c>UseHonuEntityCache</c>),
    /// unless <see cref="ODataQueryOptions{TEntity}.UseOfflineCache"/> turns that off.
    /// </summary>
    public static IServiceCollection AddODataEntityStore<TEntity>(this IServiceCollection services, Action<ODataQueryOptions<TEntity>>? configure = null)
        where TEntity : class, IModelEntity
    {
        var options = new ODataQueryOptions<TEntity>();
        configure?.Invoke(options);
        services.AddSingleton(options);
        services.AddTransient<IEntityStore<TEntity>>(sp => new ODataEntityStore<TEntity>(
            sp.GetRequiredService<ODataClient>(),
            options,
            sp.GetService<IEntityCache>()));
        return services;
    }

    /// <summary>
    /// Registers another transient store under <paramref name="serviceKey"/>, with its own sort, search and filter
    /// translation, for a list that needs different ones than the default store. The view model asks for it with
    /// <c>[FromKeyedServices(key)] IEntityStore&lt;TEntity&gt;</c>. Nothing is taken over from the default store's options:
    /// repeat the entity set, the key and the offline cache settings.
    /// </summary>
    public static IServiceCollection AddODataEntityStore<TEntity>(this IServiceCollection services, object serviceKey, Action<ODataQueryOptions<TEntity>> configure)
        where TEntity : class, IModelEntity
    {
        ArgumentNullException.ThrowIfNull(serviceKey);
        ArgumentNullException.ThrowIfNull(configure);
        var options = new ODataQueryOptions<TEntity>();
        configure(options);
        services.AddKeyedSingleton(serviceKey, options);
        services.AddKeyedTransient<IEntityStore<TEntity>>(serviceKey, (sp, _) => new ODataEntityStore<TEntity>(
            sp.GetRequiredService<ODataClient>(),
            options,
            sp.GetService<IEntityCache>()));
        return services;
    }
}
