using Honu.Maui.EntityFlow;
using Honu.Maui.EntityFlow.EF;
using Microsoft.EntityFrameworkCore;

namespace Microsoft.Maui.Hosting;

/// <summary>
/// Registration of the EF Core adapter.
/// </summary>
public static class EntityFlowEFHostingExtensions
{
    /// <summary>
    /// Checks that <see cref="IDbContextFactory{TContext}"/> is registered (call <c>AddDbContextFactory</c> first);
    /// stores are added with <c>AddEfEntityStore</c>.
    /// </summary>
    public static MauiAppBuilder UseHonuEntityFlowEF<TContext>(this MauiAppBuilder builder)
        where TContext : DbContext
    {
        ArgumentNullException.ThrowIfNull(builder);

        if (!builder.Services.Any(d => d.ServiceType == typeof(IDbContextFactory<TContext>)))
        {
            throw new InvalidOperationException($"Register IDbContextFactory<{typeof(TContext).Name}> (AddDbContextFactory) before UseHonuEntityFlowEF.");
        }

        return builder;
    }

    /// <summary>
    /// Registers a transient <see cref="IEntityStore{TEntity}"/> backed by <see cref="EfEntityStore{TContext, TEntity}"/>.
    /// </summary>
    public static IServiceCollection AddEfEntityStore<TContext, TEntity>(this IServiceCollection services, Action<EfQueryOptions<TEntity>>? configure = null)
        where TContext : DbContext
        where TEntity : class, IModelEntity
    {
        var options = new EfQueryOptions<TEntity>();
        configure?.Invoke(options);
        services.AddSingleton(options);
        services.AddTransient<IEntityStore<TEntity>>(sp => new EfEntityStore<TContext, TEntity>(sp.GetRequiredService<IDbContextFactory<TContext>>(), options));
        return services;
    }

    /// <summary>
    /// Registers another transient store under <paramref name="serviceKey"/>, with its own sort, search and filter
    /// translation, for a list that needs different ones than the default store. The view model asks for it with
    /// <c>[FromKeyedServices(key)] IEntityStore&lt;TEntity&gt;</c>. Nothing is taken over from the default store's options.
    /// </summary>
    public static IServiceCollection AddEfEntityStore<TContext, TEntity>(this IServiceCollection services, object serviceKey, Action<EfQueryOptions<TEntity>> configure)
        where TContext : DbContext
        where TEntity : class, IModelEntity
    {
        ArgumentNullException.ThrowIfNull(serviceKey);
        ArgumentNullException.ThrowIfNull(configure);
        var options = new EfQueryOptions<TEntity>();
        configure(options);
        services.AddKeyedSingleton(serviceKey, options);
        services.AddKeyedTransient<IEntityStore<TEntity>>(serviceKey, (sp, _) => new EfEntityStore<TContext, TEntity>(sp.GetRequiredService<IDbContextFactory<TContext>>(), options));
        return services;
    }
}
