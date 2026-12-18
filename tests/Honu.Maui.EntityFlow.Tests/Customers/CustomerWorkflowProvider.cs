using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class CustomerWorkflowProvider(IServiceProvider services) : EntityWorkflowProvider<Customer>
{
    public static AfterSaveAction? AfterSave { get; set; }

    private InMemoryCustomerStore Store => services.GetRequiredService<InMemoryCustomerStore>();

    private EntityFlowContext Context => services.GetRequiredService<EntityFlowContext>();

    public override Page CreateListPage(ListRequest request)
        => new ContentPage { BindingContext = new CustomerListViewModel(Store, Context, request) };

    public override Page CreateDetailPage(Customer entity)
        => new ContentPage { BindingContext = new CustomerDetailViewModel(Store, Context, entity) };

    public override Page CreateEditPage(EditContext<Customer> context)
        => new ContentPage { BindingContext = new CustomerEditViewModel(Store, Context, context) };

    public override Page? CreateFilterPage(IEntityListViewModel listViewModel)
        => new ContentPage { BindingContext = new CustomerFilterViewModel(listViewModel, Context) };

    public override AfterSaveAction ResolveAfterSave(EntitySavedContext<Customer> context) => AfterSave ?? base.ResolveAfterSave(context);
}
