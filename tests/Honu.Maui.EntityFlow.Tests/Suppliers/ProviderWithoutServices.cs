using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class ProviderWithoutServices : EntityWorkflowProvider<Supplier>
{
    public override Page CreateListPage(ListRequest request) => CreatePage<GreetingSupplierListPage, GreetingSupplierListViewModel>(request);

    public override Page CreateDetailPage(Supplier entity) => throw new NotSupportedException();

    public override Page CreateEditPage(EditContext<Supplier> context) => throw new NotSupportedException();
}
