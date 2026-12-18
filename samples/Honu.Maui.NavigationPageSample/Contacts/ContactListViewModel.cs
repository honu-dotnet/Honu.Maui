using Honu.Maui.EntityFlow;

namespace Honu.Maui.NavigationPageSample;

public sealed class ContactListViewModel(IEntityStore<Contact> store, EntityFlowContext context, ListRequest request)
    : EntityListViewModel<Contact>(store, context, request)
{
    protected override string GetPageTitle() => "Contacts";
}
