using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class CustomerDetailViewModel(IEntityStore<Customer> store, EntityFlowContext context, Customer entity)
    : EntityDetailViewModel<Customer>(store, context, entity);
