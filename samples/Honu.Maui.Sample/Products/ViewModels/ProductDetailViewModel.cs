using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

public sealed class ProductDetailViewModel(IEntityStore<Product> store, EntityFlowContext context, Product entity)
    : EntityDetailViewModel<Product>(store, context, entity);
