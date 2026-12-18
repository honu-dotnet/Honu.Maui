namespace Honu.Maui.EntityFlow;

/// <summary>
/// Fallback for entity types without a registered provider.
/// </summary>
internal sealed class UnsupportedWorkflowProvider(Type entityType) : IEntityWorkflowProvider
{
    internal static NotSupportedException Error(Type type)
        => new($"Please implement workflow provider for {type.Name}!");

    public Type EntityType { get; } = entityType;

    public Page CreateListPage(ListRequest request) => throw Error(EntityType);

    public Page CreateDetailPage(IModelEntity entity) => throw Error(EntityType);

    public Page CreateEditPage(IEditContext context) => throw Error(EntityType);

    public Page? CreateFilterPage(IEntityListViewModel listViewModel) => throw Error(EntityType);

    public bool CanOpenDetail(IModelEntity entity) => false;
}
