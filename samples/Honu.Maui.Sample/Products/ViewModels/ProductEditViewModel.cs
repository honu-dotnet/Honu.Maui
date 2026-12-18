using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

public sealed class ProductEditViewModel(IEntityStore<Product> store, EntityFlowContext context, EditContext<Product> editContext, ProductService products)
    : EntityEditViewModel<Product>(store, context, editContext)
{
    public string Title => EditContext.IsNew ? "New product" : "Edit product";

    /// <summary>
    /// Completes the values the user does not enter. Runs before the validation.
    /// </summary>
    public override async Task<Product> OnBeforeSave(HandledEventArgs args, Product modelInstance)
    {
        modelInstance.Code = modelInstance.Code.Trim().ToUpperInvariant();

        if (modelInstance is { IsNewObject: true, Position: 0 })
        {
            modelInstance.Position = await products.GetNextPositionAsync().ConfigureAwait(true);
        }

        return modelInstance;
    }

    public override void ValidateModel()
    {
        if (string.IsNullOrWhiteSpace(ModelInstance?.Name))
        {
            throw new ValidationException("Name is required.");
        }

        if (ModelInstance.Price <= 0)
        {
            throw new ValidationException("Price must be positive.");
        }
    }
}
