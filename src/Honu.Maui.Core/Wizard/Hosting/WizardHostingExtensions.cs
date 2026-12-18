namespace Microsoft.Maui.Hosting;

/// <summary>
/// Registration of the Honu wizard control.
/// </summary>
public static class WizardHostingExtensions
{
    /// <summary>
    /// Registers the Honu wizard control. Currently a no-op reserved as a stable integration point for
    /// future handler or service registrations.
    /// </summary>
    public static MauiAppBuilder UseHonuWizard(this MauiAppBuilder builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        return builder;
    }
}
