using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class CustomerFilterViewModel(IEntityListViewModel list, EntityFlowContext context)
    : EntityFilterViewModel<Customer, CustomerFilter>(list, context);
