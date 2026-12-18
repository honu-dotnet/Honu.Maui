using Honu.Maui.EntityFlow;
using Honu.Maui.Navigation;
using Honu.Maui.Popups;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;

namespace Microsoft.Maui.Hosting;

/// <summary>
/// Registration of Honu.Maui.EntityFlow.
/// </summary>
public static class EntityFlowHostingExtensions
{
    /// <summary>
    /// Registers providers, registry, navigator, toolbar interceptor, dialogs, filter store and
    /// <see cref="EntityFlowContext"/>. Requires <c>UseHonuNavigation</c>.
    /// </summary>
    public static MauiAppBuilder UseHonuEntityFlow(this MauiAppBuilder builder, Action<EntityFlowOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);
        AddHonuEntityFlow(builder.Services, configure);
        return builder;
    }

    /// <summary>
    /// Service-collection form of <see cref="UseHonuEntityFlow"/>, for tests and non-MAUI hosts.
    /// </summary>
    public static IServiceCollection AddHonuEntityFlow(this IServiceCollection services, Action<EntityFlowOptions>? configure = null)
    {
        var options = new EntityFlowOptions();
        configure?.Invoke(options);

        services.AddSingleton(options);

        foreach (var providerType in options.ProviderTypes)
        {
            services.AddSingleton(providerType);
            services.AddSingleton(typeof(IEntityWorkflowProvider), sp => sp.GetRequiredService(providerType));
        }

        services.TryAddSingleton<IEntityWorkflowRegistry, EntityWorkflowRegistry>();
        services.TryAddSingleton<IEntityFlowNavigator, EntityFlowNavigator>();
        services.TryAddSingleton<IEntityFlowDialogService, PageDialogService>();
        services.TryAddSingleton<IListFilterStore, InMemoryListFilterStore>();
        services.AddSingleton<IPageNavigationInterceptor, EntityFlowToolbarInterceptor>();
        services.TryAddSingleton(sp => new EntityFlowContext(
            sp.GetRequiredService<IEntityFlowNavigator>(),
            sp.GetRequiredService<INavigationService>(),
            sp.GetRequiredService<IEntityFlowDialogService>(),
            sp.GetRequiredService<IListFilterStore>(),
            sp.GetRequiredService<EntityFlowOptions>(),
            sp.GetService<ILoggerFactory>(),
            sp.GetService<IEntityFlowErrorHandler>(),
            sp.GetService<IWaitForm>()));

        return services;
    }
}
