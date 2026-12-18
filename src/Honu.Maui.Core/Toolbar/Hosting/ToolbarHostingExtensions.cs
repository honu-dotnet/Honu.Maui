namespace Microsoft.Maui.Hosting;

/// <summary>
/// Registration of Honu.Maui.Toolbar.
/// </summary>
public static class ToolbarHostingExtensions
{
    /// <summary>
    /// Registers Honu.Maui.Toolbar. The toolbar needs no services, so this is a stable integration point
    /// that currently changes nothing.
    /// </summary>
    public static MauiAppBuilder UseHonuToolbar(this MauiAppBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder;
    }
}
