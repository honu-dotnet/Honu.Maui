namespace Honu.Maui.EntityFlow;

/// <summary>
/// Discriminator of <see cref="AfterSaveAction"/>.
/// </summary>
public enum AfterSaveActionKind
{
    /// <summary>
    /// Show the detail of the saved entity.
    /// </summary>
    ShowDetail,

    /// <summary>
    /// Go back to the page the edit was opened from.
    /// </summary>
    GoBack,

    /// <summary>
    /// Show a custom page.
    /// </summary>
    ShowPage,
}
