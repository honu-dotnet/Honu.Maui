using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

internal sealed class RefusingWorkflowProvider : EntityWorkflowProvider<Customer>
{
    public override Page CreateListPage(ListRequest request) => new ContentPage();

    public override Page CreateDetailPage(Customer entity) => new ContentPage();

    public override Page CreateEditPage(EditContext<Customer> context) => new ContentPage();

    public override bool CanOpenDetail(Customer entity) => false;
}
