using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

/// <summary>
/// The mistakes the contract is there to catch.
/// </summary>
public sealed class MiswiredSupplierWorkflowProvider(IServiceProvider services) : SupplierWorkflowProvider(services)
{
    // Drops the request: select mode never reaches the view model.
    public override Page CreateListPage(ListRequest request) => new ContentPage { BindingContext = new SupplierListViewModel(Store, Context, null) };

    // Detail view model on the edit page.
    public override Page CreateEditPage(EditContext<Supplier> context) => new ContentPage { BindingContext = new SupplierDetailViewModel(Store, Context, new Supplier()) };

    // Page that cannot be built (in an app: a missing StaticResource, a XAML error, ...).
    public override Page CreateDetailPage(Supplier entity) => throw new InvalidOperationException("StaticResource not found for key FieldCaption");

    // No BindingContext at all.
    public override Page? CreateFilterPage(IEntityListViewModel listViewModel) => new ContentPage();
}
