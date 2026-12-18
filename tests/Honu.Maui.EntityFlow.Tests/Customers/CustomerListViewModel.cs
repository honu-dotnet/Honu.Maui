using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class CustomerListViewModel(IEntityStore<Customer> store, EntityFlowContext context, ListRequest? request)
    : EntityListViewModel<Customer>(store, context, request);
