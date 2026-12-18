using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

/// <summary>
/// Opens the customer list for suppliers.
/// </summary>
public sealed class WrongEntitySupplierWorkflowProvider(IServiceProvider services) : EntityWorkflowProvider<Supplier>
{
    public override Page CreateListPage(ListRequest request) => new ContentPage { BindingContext = new CustomerListViewModel(new InMemoryCustomerStore(), services.GetRequiredService<EntityFlowContext>(), request) };

    public override Page CreateDetailPage(Supplier entity) => new ContentPage { BindingContext = new OwnSupplierDetailViewModel(entity) };

    public override Page CreateEditPage(EditContext<Supplier> context) => new ContentPage { BindingContext = new OwnSupplierEditViewModel() };
}
