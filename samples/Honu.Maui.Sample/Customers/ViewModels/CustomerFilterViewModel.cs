using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

public sealed class CustomerFilterViewModel(IEntityListViewModel list, EntityFlowContext context)
    : EntityFilterViewModel<Customer, CustomerFilter>(list, context);
