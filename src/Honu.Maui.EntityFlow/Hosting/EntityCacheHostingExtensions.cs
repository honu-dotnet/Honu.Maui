using Honu.Maui.EntityFlow;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace Microsoft.Maui.Hosting;

/// <summary>
/// Registration of the offline entity cache.
/// </summary>
public static class EntityCacheHostingExtensions
{
    /// <summary>
    /// Registers <see cref="FileEntityCache"/> as the singleton <see cref="IEntityCache"/>, with its key in
    /// <c>SecureStorage</c>. Stores that support it (OData) then keep offline copies of the entities they load.
    /// Call <see cref="IEntityCache.ClearAsync"/> when the user signs out.
    /// </summary>
    public static MauiAppBuilder UseHonuEntityCache(this MauiAppBuilder builder, Action<FileEntityCacheOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        AddHonuEntityCache(builder.Services, configure);
        return builder;
    }

    /// <summary>
    /// Service-collection form of <see cref="UseHonuEntityCache"/>.
    /// </summary>
    public static IServiceCollection AddHonuEntityCache(this IServiceCollection services, Action<FileEntityCacheOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        var options = new FileEntityCacheOptions();
        configure?.Invoke(options);

        services.TryAddSingleton<IEntityCacheKeyProvider, SecureStorageEntityCacheKeyProvider>();
        services.TryAddSingleton(sp => new FileEntityCache(
            options,
            sp.GetRequiredService<IEntityCacheKeyProvider>(),
            sp.GetService<ILogger<FileEntityCache>>()));
        services.TryAddSingleton<IEntityCache>(sp => sp.GetRequiredService<FileEntityCache>());
        return services;
    }
}
