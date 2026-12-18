using DevExpress.Xpo;
using Honu.Maui.EntityFlow;
using Honu.Maui.EntityFlow.Xpo;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Microsoft.Maui.Hosting;

/// <summary>
/// Registration of the XPO adapter.
/// </summary>
public static class EntityFlowXpoHostingExtensions
{
    /// <summary>
    /// Registers the unit-of-work factory used by XPO stores.
    /// </summary>
    public static MauiAppBuilder UseHonuEntityFlowXpo(this MauiAppBuilder builder, Func<UnitOfWork> unitOfWorkFactory)
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(unitOfWorkFactory);
        builder.Services.TryAddSingleton(unitOfWorkFactory);
        return builder;
    }

    /// <summary>
    /// Registers a transient <see cref="IEntityStore{TEntity}"/> backed by <see cref="XpoEntityStore{TEntity}"/>.
    /// </summary>
    public static IServiceCollection AddXpoEntityStore<TEntity>(this IServiceCollection services, Action<XpoQueryOptions<TEntity>>? configure = null)
        where TEntity : class, IModelEntity
    {
        var options = new XpoQueryOptions<TEntity>();
        configure?.Invoke(options);
        services.AddSingleton(options);
        services.AddTransient<IEntityStore<TEntity>>(sp => new XpoEntityStore<TEntity>(sp.GetRequiredService<Func<UnitOfWork>>(), options));
        return services;
    }

    /// <summary>
    /// Registers another transient store under <paramref name="serviceKey"/>, with its own sort, search and filter
    /// translation, for a list that needs different ones than the default store. The view model asks for it with
    /// <c>[FromKeyedServices(key)] IEntityStore&lt;TEntity&gt;</c>. Nothing is taken over from the default store's options.
    /// </summary>
    public static IServiceCollection AddXpoEntityStore<TEntity>(this IServiceCollection services, object serviceKey, Action<XpoQueryOptions<TEntity>> configure)
        where TEntity : class, IModelEntity
    {
        ArgumentNullException.ThrowIfNull(serviceKey);
        ArgumentNullException.ThrowIfNull(configure);
        var options = new XpoQueryOptions<TEntity>();
        configure(options);
        services.AddKeyedSingleton(serviceKey, options);
        services.AddKeyedTransient<IEntityStore<TEntity>>(serviceKey, (sp, _) => new XpoEntityStore<TEntity>(sp.GetRequiredService<Func<UnitOfWork>>(), options));
        return services;
    }
}
