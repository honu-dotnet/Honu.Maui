using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class SupplierListViewModel(IEntityStore<Supplier> store, EntityFlowContext context, ListRequest? request)
    : EntityListViewModel<Supplier>(store, context, request);
