using Honu.Maui.EntityFlow;

namespace Honu.Maui.NavigationPageSample;

/// <summary>
/// The pages of a contact: list, detail and edit.
/// </summary>
public sealed class ContactWorkflowProvider(IServiceProvider services) : EntityWorkflowProvider<Contact>(services)
{
    public override Page CreateListPage(ListRequest request) => CreatePage<ContactListPage, ContactListViewModel>(request);

    public override Page CreateDetailPage(Contact entity) => CreatePage<ContactDetailPage, ContactDetailViewModel>(entity);

    public override Page CreateEditPage(EditContext<Contact> context) => CreatePage<ContactEditPage, ContactEditViewModel>(context);
}
