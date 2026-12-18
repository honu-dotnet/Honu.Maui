using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

/// <summary>
/// A second list of the same entity, with its own store.
/// </summary>
public sealed class SupplierPickerViewModel([FromKeyedServices("picker")] IEntityStore<Supplier> store, EntityFlowContext context, ListRequest? request)
    : EntityListViewModel<Supplier>(store, context, request);
