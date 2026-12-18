using System.Runtime.CompilerServices;

namespace Honu.Maui.Pages;

/// <summary>
/// <see cref="Page.Appearing"/> and <see cref="Page.Disappearing"/> of a page without the pair MAUI raises when
/// a popup opens above the page and closes again.
/// </summary>
internal sealed class PageVisibility
{
    private static readonly ConditionalWeakTable<Page, PageVisibility> Instances = new();

    private readonly Page _page;
    private bool _isUndecided;
    private bool _isCovered;

    private PageVisibility(Page page)
    {
        _page = page;
        page.NavigatedFrom += OnNavigatedFrom;
        page.Appearing += OnAppearing;
        page.Disappearing += OnDisappearing;
    }

    public event EventHandler? Appearing;

    public event EventHandler? Disappearing;

    public static PageVisibility Of(Page page) => Instances.GetValue(page, p => new PageVisibility(p));

    /// <summary>
    /// Reports that <paramref name="page"/> was left while a popup covered it. MAUI raises nothing then, its
    /// <see cref="Page.Disappearing"/> came when the popup opened.
    /// </summary>
    public static void LeaveCovered(Page? page)
    {
        if (page is null)
        {
            return;
        }

        if (page is MultiPage<Page> container)
        {
            LeaveCovered(container.CurrentPage);
        }

        if (Instances.TryGetValue(page, out var visibility) && (visibility._isCovered || visibility._isUndecided))
        {
            visibility._isUndecided = false;
            visibility._isCovered = false;
            visibility.Disappearing?.Invoke(page, EventArgs.Empty);
        }
    }

    private void OnDisappearing(object? sender, EventArgs e)
    {
        // Shell adds a modal page to the stack only after this event; NavigatedFrom follows when it is there.
        if (IsInCurrentShellSection() && !OverlayPage.IsOpen(_page.Navigation))
        {
            _isUndecided = true;
            return;
        }

        Decide();
    }

    private void OnNavigatedFrom(object? sender, NavigatedFromEventArgs e)
    {
        if (_isUndecided)
        {
            Decide();
        }
    }

    /// <summary>
    /// False outside Shell and after switching to another tab, which raises no NavigatedFrom.
    /// </summary>
    private bool IsInCurrentShellSection()
    {
        for (Element? element = _page; element is not null; element = element.Parent)
        {
            if (element is ShellSection section)
            {
                return section.Parent is ShellItem item
                    && item.CurrentItem == section
                    && item.Parent is Shell shell
                    && shell.CurrentItem == item;
            }
        }

        return false;
    }

    private void Decide()
    {
        _isUndecided = false;
        if (OverlayPage.IsOpen(_page.Navigation))
        {
            _isCovered = true;
            return;
        }

        Disappearing?.Invoke(_page, EventArgs.Empty);
    }

    private void OnAppearing(object? sender, EventArgs e)
    {
        if (_isUndecided)
        {
            Decide();
        }

        if (_isCovered)
        {
            _isCovered = false;
            return;
        }

        Appearing?.Invoke(_page, e);
    }
}
