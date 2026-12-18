using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

/// <summary>
/// Opens the picker for select mode, the normal list otherwise.
/// </summary>
public sealed class TwoListSupplierWorkflowProvider(IServiceProvider services) : EntityWorkflowProvider<Supplier>(services)
{
    public override Page CreateListPage(ListRequest request)
        => request.IsSelectMode
            ? CreatePage<SupplierPickerPage, SupplierPickerViewModel>(request)
            : CreatePage<GreetingSupplierListPage, GreetingSupplierListViewModel>(request);

    public override Page CreateDetailPage(Supplier entity) => CreatePage<SupplierDetailPage, SupplierDetailViewModel>(entity);

    public override Page CreateEditPage(EditContext<Supplier> context) => CreatePage<SupplierEditPage, SupplierEditViewModel>(context);
}
