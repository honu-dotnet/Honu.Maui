using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class SupplierFilterViewModel(IEntityListViewModel list, EntityFlowContext context)
    : EntityFilterViewModel<Supplier, SupplierFilter>(list, context);
