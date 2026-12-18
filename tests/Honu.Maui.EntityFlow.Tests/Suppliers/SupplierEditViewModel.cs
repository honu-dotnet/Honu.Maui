using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class SupplierEditViewModel(IEntityStore<Supplier> store, EntityFlowContext context, EditContext<Supplier> editContext)
    : EntityEditViewModel<Supplier>(store, context, editContext);
