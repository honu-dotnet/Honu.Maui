namespace Honu.Maui.EntityFlow;

/// <summary>
/// What the navigator does after an edit was saved: show the detail, go back, or show a custom page.
/// Resolved by the workflow provider.
/// </summary>
public sealed class AfterSaveAction
{
    private AfterSaveAction(AfterSaveActionKind kind, Page? page)
    {
        Kind = kind;
        Page = page;
    }

    /// <summary>
    /// Replace the edit flow with the detail of the saved entity.
    /// </summary>
    public static AfterSaveAction ShowDetail { get; } = new(AfterSaveActionKind.ShowDetail, null);

    /// <summary>
    /// Close the edit page and return to the page it was opened from, which may be the detail.
    /// </summary>
    public static AfterSaveAction GoBack { get; } = new(AfterSaveActionKind.GoBack, null);

    /// <summary>
    /// The kind of the action.
    /// </summary>
    public AfterSaveActionKind Kind { get; }

    /// <summary>
    /// The page to show when <see cref="Kind"/> is <see cref="AfterSaveActionKind.ShowPage"/>.
    /// </summary>
    public Page? Page { get; }

    /// <summary>
    /// Replace the edit flow with <paramref name="page"/>.
    /// </summary>
    public static AfterSaveAction Show(Page page)
    {
        ArgumentNullException.ThrowIfNull(page);
        return new(AfterSaveActionKind.ShowPage, page);
    }
}
