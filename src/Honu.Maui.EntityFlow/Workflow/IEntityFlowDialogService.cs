namespace Honu.Maui.EntityFlow;

/// <summary>
/// The two questions EntityFlow asks the user: pick a sort option and confirm discarding changes.
/// The default implementation uses MAUI's built-in action sheet and alert on the current page.
/// </summary>
public interface IEntityFlowDialogService
{
    /// <summary>
    /// Lets the user choose one of <paramref name="options"/>; null when cancelled.
    /// </summary>
    Task<string?> ChooseAsync(string title, string cancel, IReadOnlyList<string> options);

    /// <summary>
    /// Asks a yes/no question; true for <paramref name="accept"/>.
    /// </summary>
    Task<bool> ConfirmAsync(string title, string message, string accept, string cancel);
}
