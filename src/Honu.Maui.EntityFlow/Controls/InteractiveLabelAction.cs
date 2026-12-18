namespace Honu.Maui.EntityFlow.Controls;

/// <summary>
/// What tapping an <see cref="InteractiveLabel"/> does.
/// </summary>
public enum InteractiveLabelAction
{
    /// <summary>
    /// Nothing; the label is plain text (unless <see cref="InteractiveLabel.Command"/> is set).
    /// </summary>
    None,

    /// <summary>
    /// Opens the detail of <see cref="InteractiveLabel.Entity"/> through <see cref="IEntityFlowNavigator"/>.
    /// </summary>
    ShowDetail,

    /// <summary>
    /// Dials the text; when the device cannot dial, offers to copy it.
    /// </summary>
    Phone,

    /// <summary>
    /// Opens a new email to the text; when no email app is available, offers to copy it.
    /// </summary>
    Email,

    /// <summary>
    /// Opens the text as a link (https:// is assumed without a scheme); on failure offers to copy it.
    /// </summary>
    Uri,
}
