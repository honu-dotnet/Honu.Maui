using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class OwnViewModelsSupplierWorkflowProvider : EntityWorkflowProvider<Supplier>
{
    public override Page CreateListPage(ListRequest request) => new ContentPage { BindingContext = new OwnSupplierListViewModel(request) };

    public override Page CreateDetailPage(Supplier entity) => new ContentPage { BindingContext = new OwnSupplierDetailViewModel(entity) };

    public override Page CreateEditPage(EditContext<Supplier> context) => new ContentPage { BindingContext = new OwnSupplierEditViewModel() };
}
