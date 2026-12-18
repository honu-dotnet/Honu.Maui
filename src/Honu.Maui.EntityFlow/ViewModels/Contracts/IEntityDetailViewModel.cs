using System.Windows.Input;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// What the workflow and its toolbar read from a detail view model.
/// </summary>
public interface IEntityDetailViewModel
{
    /// <summary>
    /// Whether the entity may be edited.
    /// </summary>
    bool IsEditable { get; }

    /// <summary>
    /// Opens the edit page.
    /// </summary>
    ICommand EditCommand { get; }

    /// <summary>
    /// The entity shown.
    /// </summary>
    IModelEntity? Entity { get; }
}
