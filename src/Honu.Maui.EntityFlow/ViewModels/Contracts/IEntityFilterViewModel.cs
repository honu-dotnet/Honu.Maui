using System.Windows.Input;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// What a list reads from its filter view model.
/// </summary>
public interface IEntityFilterViewModel
{
    /// <summary>
    /// The list this filter belongs to.
    /// </summary>
    IEntityListViewModel ListViewModel { get; }

    /// <summary>
    /// Whether a filter is applied.
    /// </summary>
    bool HasFilter { get; }

    /// <summary>
    /// The applied filter, passed to the store in <see cref="EntityQuery.Filter"/>.
    /// </summary>
    IFilterObject? FilterObject { get; }

    /// <summary>
    /// Applies the edited filter.
    /// </summary>
    ICommand ApplyFilterCommand { get; }

    /// <summary>
    /// Clears the filter.
    /// </summary>
    ICommand CancelFilterCommand { get; }

    /// <summary>
    /// Loads the stored filter, once.
    /// </summary>
    Task EnsureLoadedAsync();
}
