using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

/// <summary>
/// A correctly wired provider.
/// </summary>
public class SupplierWorkflowProvider(IServiceProvider services) : EntityWorkflowProvider<Supplier>
{
    protected IEntityStore<Supplier> Store => services.GetRequiredService<IEntityStore<Supplier>>();

    protected EntityFlowContext Context => services.GetRequiredService<EntityFlowContext>();

    public override Page CreateListPage(ListRequest request) => new ContentPage { BindingContext = new SupplierListViewModel(Store, Context, request) };

    public override Page CreateDetailPage(Supplier entity) => new ContentPage { BindingContext = new SupplierDetailViewModel(Store, Context, entity) };

    public override Page CreateEditPage(EditContext<Supplier> context) => new ContentPage { BindingContext = new SupplierEditViewModel(Store, Context, context) };
}
