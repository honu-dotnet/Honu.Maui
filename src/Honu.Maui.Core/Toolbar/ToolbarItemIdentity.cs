namespace Honu.Maui.Toolbar;

/// <summary>
/// Attached identifier marking the <see cref="ToolbarItem"/>s created by Honu, so a rebuild touches only
/// its own items and leaves items declared in XAML alone.
/// </summary>
public static class ToolbarItemIdentity
{
    /// <summary>
    /// The attached identifier property.
    /// </summary>
    public static readonly BindableProperty IdentifierProperty =
        BindableProperty.CreateAttached("Identifier", typeof(string), typeof(ToolbarItemIdentity), null);

    /// <summary>
    /// Gets the Honu identifier of <paramref name="item"/>, or null for items Honu did not create.
    /// </summary>
    public static string? GetIdentifier(ToolbarItem item) => (string?)item.GetValue(IdentifierProperty);

    /// <summary>
    /// Sets the Honu identifier of <paramref name="item"/>.
    /// </summary>
    public static void SetIdentifier(ToolbarItem item, string? identifier) => item.SetValue(IdentifierProperty, identifier);
}
