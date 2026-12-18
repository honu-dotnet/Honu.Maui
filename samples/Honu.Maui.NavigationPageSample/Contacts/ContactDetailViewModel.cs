using Honu.Maui.EntityFlow;

namespace Honu.Maui.NavigationPageSample;

public sealed class ContactDetailViewModel(IEntityStore<Contact> store, EntityFlowContext context, Contact entity)
    : EntityDetailViewModel<Contact>(store, context, entity);
