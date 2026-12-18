using Honu.Maui.Popups;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Microsoft.Maui.Hosting;

/// <summary>
/// Registration of Honu.Maui.Popups.
/// </summary>
public static class PopupsHostingExtensions
{
    /// <summary>
    /// Registers <see cref="IDialogService"/> and <see cref="IWaitForm"/>. Requires <c>UseHonuNavigation</c>, and
    /// <c>UseMauiCommunityToolkit</c> right after <c>UseMauiApp</c>.
    /// </summary>
    public static MauiAppBuilder UseHonuPopups(this MauiAppBuilder builder, Action<HonuPopupsOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(builder);

        var options = new HonuPopupsOptions();
        configure?.Invoke(options);

        builder.Services.AddSingleton(options);
        builder.Services.TryAddSingleton<IDialogService, DialogService>();
        builder.Services.TryAddSingleton<IWaitForm, WaitForm>();
        return builder;
    }
}
