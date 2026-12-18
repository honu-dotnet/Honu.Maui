using CommunityToolkit.Mvvm.Input;
using Honu.Maui.Navigation;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// What the workflow and its toolbar read from an edit view model; also a back
/// guard so unsaved changes can be confirmed.
/// </summary>
public interface IEntityEditViewModel : IBackNavigationGuard
{
    /// <summary>
    /// Whether the entity may be edited (drives the Save item).
    /// </summary>
    bool IsEditable { get; }

    /// <summary>
    /// Whether something changed since the page was initialised or saved.
    /// </summary>
    bool IsChangedRecord { get; }

    /// <summary>
    /// Saves the entity.
    /// </summary>
    IAsyncRelayCommand SaveCommand { get; }
}
