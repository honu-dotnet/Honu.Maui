using System.ComponentModel.DataAnnotations;
using Honu.Maui.EntityFlow;

namespace Honu.Maui.NavigationPageSample;

public sealed class ContactEditViewModel(IEntityStore<Contact> store, EntityFlowContext context, EditContext<Contact> editContext)
    : EntityEditViewModel<Contact>(store, context, editContext)
{
    public string Title => EditContext.IsNew ? "New contact" : "Edit contact";

    public override void ValidateModel()
    {
        if (string.IsNullOrWhiteSpace(ModelInstance?.Name))
        {
            throw new ValidationException("Name is required.");
        }
    }
}
