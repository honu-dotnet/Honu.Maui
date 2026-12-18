using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class GreetingSupplierListViewModel(IEntityStore<Supplier> store, EntityFlowContext context, ListRequest? request, Greeter greeter)
    : EntityListViewModel<Supplier>(store, context, request)
{
    public Greeter Greeter { get; } = greeter;

    public IEntityStore<Supplier> UsedStore => Store;
}
