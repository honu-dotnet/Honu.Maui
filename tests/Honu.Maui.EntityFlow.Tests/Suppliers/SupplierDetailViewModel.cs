using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class SupplierDetailViewModel(IEntityStore<Supplier> store, EntityFlowContext context, Supplier entity)
    : EntityDetailViewModel<Supplier>(store, context, entity);
