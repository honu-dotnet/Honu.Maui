namespace Honu.Maui.EntityFlow;

/// <summary>
/// Untyped workflow provider: creates the pages of one entity type. Used by code that only knows the
/// entity at runtime.
/// </summary>
public interface IEntityWorkflowProvider
{
    /// <summary>
    /// The entity type this provider serves.
    /// </summary>
    Type EntityType { get; }

    /// <summary>
    /// Creates the list page.
    /// </summary>
    Page CreateListPage(ListRequest request);

    /// <summary>
    /// Creates the detail page of <paramref name="entity"/>.
    /// </summary>
    Page CreateDetailPage(IModelEntity entity);

    /// <summary>
    /// Creates the edit page for <paramref name="context"/>.
    /// </summary>
    Page CreateEditPage(IEditContext context);

    /// <summary>
    /// Creates the filter page of a list, or null when the list has no filter.
    /// </summary>
    Page? CreateFilterPage(IEntityListViewModel listViewModel);

    /// <summary>
    /// Whether the detail of <paramref name="entity"/> may be opened.
    /// </summary>
    bool CanOpenDetail(IModelEntity entity);
}
