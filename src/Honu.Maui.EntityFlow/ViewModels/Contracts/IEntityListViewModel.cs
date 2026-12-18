using System.Windows.Input;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// What the workflow, its toolbar and the list control read from a list view model.
/// </summary>
public interface IEntityListViewModel
{
    /// <summary>
    /// List identity.
    /// </summary>
    string ListViewId { get; }

    /// <summary>
    /// Page title.
    /// </summary>
    string PageTitle { get; }

    /// <summary>
    /// Whether items are being loaded; the list control then shows an indicator and no "empty" message. Raise
    /// <see cref="System.ComponentModel.INotifyPropertyChanged.PropertyChanged"/> when it changes.
    /// </summary>
    bool IsBusy { get; }

    /// <summary>
    /// Whether the list is in select mode.
    /// </summary>
    bool IsSelectMode { get; }

    /// <summary>
    /// Whether select mode selects several items; when false, a tapped item is returned right away.
    /// </summary>
    bool AllowMultipleSelection { get; }

    /// <summary>
    /// Whether the filter action is offered.
    /// </summary>
    bool IsFilterEnabled { get; }

    /// <summary>
    /// Whether a filter is applied.
    /// </summary>
    bool HasFilter { get; }

    /// <summary>
    /// Opens the filter.
    /// </summary>
    ICommand FilterCommand { get; }

    /// <summary>
    /// Whether sorting is offered.
    /// </summary>
    bool IsSortEnabled { get; }

    /// <summary>
    /// Lets the user choose a sort option.
    /// </summary>
    ICommand SortCommand { get; }

    /// <summary>
    /// Whether creating a new entity is offered.
    /// </summary>
    bool IsAddButtonVisible { get; }

    /// <summary>
    /// Creates a new entity.
    /// </summary>
    ICommand AddCommand { get; }

    /// <summary>
    /// Reloads the list from the first page.
    /// </summary>
    ICommand ReloadListViewCommand { get; }

    /// <summary>
    /// Confirms the selection in select mode.
    /// </summary>
    ICommand ConfirmSelectionCommand { get; }

    /// <summary>
    /// Selected items in select mode (list controls keep this in sync with the view's selection).
    /// </summary>
    IList<object> SelectedItems { get; }

    /// <summary>
    /// Handles a tapped item: opens its detail; in select mode toggles its selection, or returns it when only one
    /// item can be selected.
    /// </summary>
    ICommand SelectionChanged { get; }

    /// <summary>
    /// Searches for the string parameter; null clears the search.
    /// </summary>
    ICommand SearchCommand { get; }

    /// <summary>
    /// Called by the filter view model after the filter was applied or cleared; reloads the list.
    /// </summary>
    Task OnFilterChangedAsync(IEntityFilterViewModel filterViewModel);
}
