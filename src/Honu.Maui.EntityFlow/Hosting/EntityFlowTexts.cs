namespace Honu.Maui.EntityFlow;

/// <summary>
/// Texts EntityFlow shows to the user; localise them by setting these at startup.
/// </summary>
public sealed class EntityFlowTexts
{
    /// <summary>
    /// Title of the sort chooser.
    /// </summary>
    public string SortTitle { get; set; } = "Sort";

    /// <summary>
    /// Cancel caption.
    /// </summary>
    public string Cancel { get; set; } = "Cancel";

    /// <summary>
    /// Title of the discard-changes question.
    /// </summary>
    public string DiscardChangesTitle { get; set; } = "Discard changes?";

    /// <summary>
    /// Message of the discard-changes question.
    /// </summary>
    public string DiscardChangesMessage { get; set; } = "Your changes have not been saved.";

    /// <summary>
    /// Accept caption of the discard-changes question.
    /// </summary>
    public string DiscardChangesAccept { get; set; } = "Discard";

    /// <summary>
    /// Cancel caption of the discard-changes question.
    /// </summary>
    public string DiscardChangesCancel { get; set; } = "Keep editing";

    /// <summary>
    /// Message of the wait form while saving.
    /// </summary>
    public string Saving { get; set; } = "Saving…";

    /// <summary>
    /// Title shown when a phone number, email address or link cannot be opened.
    /// </summary>
    public string CannotOpenTitle { get; set; } = "Cannot open";

    /// <summary>
    /// Message shown when the device cannot dial; the number can be copied instead.
    /// </summary>
    public string CannotDialMessage { get; set; } = "This device cannot make phone calls. Copy the number?";

    /// <summary>
    /// Message shown when no email app is available; the address can be copied instead.
    /// </summary>
    public string CannotEmailMessage { get; set; } = "No email app is available. Copy the address?";

    /// <summary>
    /// Message shown when a link cannot be opened; the link can be copied instead.
    /// </summary>
    public string CannotOpenLinkMessage { get; set; } = "The link cannot be opened. Copy it?";

    /// <summary>
    /// Copy caption.
    /// </summary>
    public string Copy { get; set; } = "Copy";

    /// <summary>
    /// Why an offline copy (see <see cref="IEntityCache"/>) cannot be edited.
    /// </summary>
    public string OfflineCopyNotEditable { get; set; } = "You are offline; this is a saved copy and cannot be edited.";
}
