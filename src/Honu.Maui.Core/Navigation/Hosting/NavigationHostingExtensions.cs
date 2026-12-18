using Honu.Maui.Navigation;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Microsoft.Maui.Hosting;

/// <summary>
/// Registration of Honu.Maui.Navigation.
/// </summary>
public static class NavigationHostingExtensions
{
    /// <summary>
    /// Registers <see cref="INavigationService"/> (and <see cref="IShellNavigationService"/>), the selected
    /// <see cref="INavigationHost"/> and the configured interceptors.
    /// </summary>
    public static MauiAppBuilder UseHonuNavigation(this MauiAppBuilder builder, Action<HonuNavigationOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);

        var options = new HonuNavigationOptions();
        configure?.Invoke(options);

        var services = builder.Services;
        services.AddSingleton(options);
        services.AddSingleton(typeof(INavigationHost), options.HostType);
        services.AddSingleton<NavigationService>();
        services.TryAddSingleton<INavigationService>(sp => sp.GetRequiredService<NavigationService>());
        services.TryAddSingleton<IShellNavigationService>(sp => sp.GetRequiredService<NavigationService>());

        options.RegisterInterceptors(services);

        return builder;
    }
}
