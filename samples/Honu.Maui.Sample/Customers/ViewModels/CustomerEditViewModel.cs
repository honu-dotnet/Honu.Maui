using System.ComponentModel.DataAnnotations;
using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

public sealed class CustomerEditViewModel(IEntityStore<Customer> store, EntityFlowContext context, EditContext<Customer> editContext)
    : EntityEditViewModel<Customer>(store, context, editContext)
{
    public string Title => EditContext.IsNew ? "New customer" : "Edit customer";

    public override void ValidateModel()
    {
        if (string.IsNullOrWhiteSpace(ModelInstance?.Name))
        {
            throw new ValidationException("Name is required.");
        }

        if (!string.IsNullOrEmpty(ModelInstance.Email) && !ModelInstance.Email.Contains('@', StringComparison.Ordinal))
        {
            throw new ValidationException("Email is not valid.");
        }
    }
}
