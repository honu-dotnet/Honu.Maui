namespace Honu.Maui.Navigation;

/// <summary>
/// Per-push options.
/// </summary>
public sealed record NavigationOptions
{
    /// <summary>
    /// Default options: animated, nothing replaced.
    /// </summary>
    public static NavigationOptions Default { get; } = new();

    /// <summary>
    /// Whether the transition is animated.
    /// </summary>
    public bool Animate { get; init; } = true;

    /// <summary>
    /// Tab to select when the pushed page is a <see cref="TabbedPage"/>.
    /// </summary>
    public int? SelectedTabIndex { get; init; }

    /// <summary>
    /// Number of pages from the top of the stack to remove once the new page is shown.
    /// Ignored when <see cref="ReplacePages"/> is set.
    /// </summary>
    public int ReplaceTopCount { get; init; }

    /// <summary>
    /// Exact pages to remove once the new page is shown.
    /// </summary>
    public IReadOnlyList<Page>? ReplacePages { get; init; }

    /// <summary>
    /// Copy with <see cref="Animate"/> set.
    /// </summary>
    public NavigationOptions UseAnimate(bool animate) => this with { Animate = animate };

    /// <summary>
    /// Copy with <see cref="SelectedTabIndex"/> set.
    /// </summary>
    public NavigationOptions UseTabIndex(int tabIndex) => this with { SelectedTabIndex = tabIndex };

    /// <summary>
    /// Copy with <see cref="ReplaceTopCount"/> set.
    /// </summary>
    public NavigationOptions UsePagesToRemove(int count) => this with { ReplaceTopCount = count };

    /// <summary>
    /// Copy with <see cref="ReplacePages"/> set.
    /// </summary>
    public NavigationOptions UseReplacePages(IEnumerable<Page> pages) => this with { ReplacePages = pages.ToArray() };
}
