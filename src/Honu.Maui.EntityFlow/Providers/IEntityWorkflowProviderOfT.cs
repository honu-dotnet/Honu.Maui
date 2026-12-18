namespace Honu.Maui.EntityFlow;

/// <summary>
/// Typed workflow provider: typed page factories plus edit-context creation and the after-save
/// resolution that customises the workflow.
/// </summary>
public interface IEntityWorkflowProvider<TEntity> : IEntityWorkflowProvider
    where TEntity : class, IModelEntity
{
    /// <summary>
    /// Creates the detail page of <paramref name="entity"/>.
    /// </summary>
    Page CreateDetailPage(TEntity entity);

    /// <summary>
    /// Creates the edit page for <paramref name="context"/>.
    /// </summary>
    Page CreateEditPage(EditContext<TEntity> context);

    /// <summary>
    /// Returns whether a detail can be opened for <paramref name="entity"/>.
    /// </summary>
    bool CanOpenDetail(TEntity entity);

    /// <summary>
    /// Creates the edit context for <paramref name="entity"/>, or for a new entity when <see langword="null"/>.
    /// </summary>
    EditContext<TEntity> CreateEditContext(TEntity? entity);

    /// <summary>
    /// Decides what happens after <paramref name="context"/> was saved.
    /// </summary>
    AfterSaveAction ResolveAfterSave(EntitySavedContext<TEntity> context);
}
