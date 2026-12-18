using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// The pages of a product. A new product continues to a page of the app instead of the detail.
/// </summary>
public sealed class ProductWorkflowProvider(IServiceProvider services) : EntityWorkflowProvider<Product>(services)
{
    public override Page CreateListPage(ListRequest request) => CreatePage<ProductListPage, ProductListViewModel>(request);

    public override Page CreateDetailPage(Product entity) => CreatePage<ProductDetailPage, ProductDetailViewModel>(entity);

    public override Page CreateEditPage(EditContext<Product> context) => CreatePage<ProductEditPage, ProductEditViewModel>(context);

    public override AfterSaveAction ResolveAfterSave(EntitySavedContext<Product> context)
        => context.WasNew
            ? AfterSaveAction.Show(CreatePage<ProductLabelPage, ProductLabelViewModel>(context.Entity))
            : AfterSaveAction.ShowDetail;
}
