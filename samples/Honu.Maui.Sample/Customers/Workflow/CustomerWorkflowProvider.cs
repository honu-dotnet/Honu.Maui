using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// The pages of a customer. <c>CreatePage</c> builds the view model and the page: the store and
/// <see cref="EntityFlowContext"/> come from the container, the rest from the argument.
/// </summary>
public sealed class CustomerWorkflowProvider(IServiceProvider services) : EntityWorkflowProvider<Customer>(services)
{
    public override Page CreateListPage(ListRequest request) => CreatePage<CustomerListPage, CustomerListViewModel>(request);

    public override Page CreateDetailPage(Customer entity) => CreatePage<CustomerDetailPage, CustomerDetailViewModel>(entity);

    public override Page CreateEditPage(EditContext<Customer> context) => CreatePage<CustomerEditPage, CustomerEditViewModel>(context);

    public override Page? CreateFilterPage(IEntityListViewModel listViewModel) => CreatePage<CustomerFilterPage, CustomerFilterViewModel>(listViewModel);
}
