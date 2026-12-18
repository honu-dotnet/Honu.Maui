using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class InjectingSupplierWorkflowProvider(IServiceProvider services) : EntityWorkflowProvider<Supplier>(services)
{
    public override Page CreateListPage(ListRequest request) => CreatePage<GreetingSupplierListPage, GreetingSupplierListViewModel>(request);

    public override Page CreateDetailPage(Supplier entity) => CreatePage<SupplierDetailPage, SupplierDetailViewModel>(entity);

    public override Page CreateEditPage(EditContext<Supplier> context) => CreatePage<SupplierEditPage, SupplierEditViewModel>(context);

    public override Page? CreateFilterPage(IEntityListViewModel listViewModel) => CreatePage<SupplierFilterPage, SupplierFilterViewModel>(listViewModel);
}
