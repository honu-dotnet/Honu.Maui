using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// The pages of an order. The workflow differs from the default in one step: saving a new order goes back
/// to the list instead of opening the detail.
/// </summary>
public sealed class OrderWorkflowProvider(IServiceProvider services) : EntityWorkflowProvider<Order>(services)
{
    public override Page CreateListPage(ListRequest request) => CreatePage<OrderListPage, OrderListViewModel>(request);

    public override Page CreateDetailPage(Order entity) => CreatePage<OrderDetailPage, OrderDetailViewModel>(entity);

    public override Page CreateEditPage(EditContext<Order> context) => CreatePage<OrderEditPage, OrderEditViewModel>(context);

    public override AfterSaveAction ResolveAfterSave(EntitySavedContext<Order> context)
        => context.WasNew ? AfterSaveAction.GoBack : AfterSaveAction.ShowDetail;
}
