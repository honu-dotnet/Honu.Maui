namespace Honu.Maui.EntityFlow;

/// <summary>
/// Typed fallback for entity types without a registered provider.
/// </summary>
internal sealed class UnsupportedWorkflowProvider<TEntity> : IEntityWorkflowProvider<TEntity>
    where TEntity : class, IModelEntity
{
    private static NotSupportedException Error => UnsupportedWorkflowProvider.Error(typeof(TEntity));

    public Type EntityType => typeof(TEntity);

    public Page CreateListPage(ListRequest request) => throw Error;

    public Page CreateDetailPage(TEntity entity) => throw Error;

    public Page CreateDetailPage(IModelEntity entity) => throw Error;

    public Page CreateEditPage(EditContext<TEntity> context) => throw Error;

    public Page CreateEditPage(IEditContext context) => throw Error;

    public Page? CreateFilterPage(IEntityListViewModel listViewModel) => throw Error;

    public bool CanOpenDetail(TEntity entity) => false;

    public bool CanOpenDetail(IModelEntity entity) => false;

    public EditContext<TEntity> CreateEditContext(TEntity? entity) => throw Error;

    public AfterSaveAction ResolveAfterSave(EntitySavedContext<TEntity> context) => throw Error;
}
