namespace Honu.Maui.EntityFlow;

/// <summary>
/// Caption, icons and automation id of one workflow toolbar item.
/// </summary>
public sealed class EntityFlowToolbarItemOptions
{
    /// <summary>
    /// Creates the options.
    /// </summary>
    public EntityFlowToolbarItemOptions(string text, string automationId)
    {
        Text = text;
        AutomationId = automationId;
    }

    /// <summary>
    /// Caption, shown when no icon is set.
    /// </summary>
    public string Text { get; set; }

    /// <summary>
    /// Icon.
    /// </summary>
    public ImageSource? Icon { get; set; }

    /// <summary>
    /// Icon used while the item's state is active (the filter item while a filter is applied).
    /// </summary>
    public ImageSource? ActiveIcon { get; set; }

    /// <summary>
    /// Automation id; also the toolbar item identifier.
    /// </summary>
    public string AutomationId { get; set; }
}
