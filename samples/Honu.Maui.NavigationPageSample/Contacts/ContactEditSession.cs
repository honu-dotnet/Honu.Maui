using Honu.Maui.EntityFlow;

namespace Honu.Maui.NavigationPageSample;

/// <summary>
/// One edit: holds a copy of the contact and writes it back on save.
/// </summary>
internal sealed class ContactEditSession(ContactStore store, Contact contact) : IEntityEditSession<Contact>
{
    public Contact Entity { get; } = contact;

    public bool IsNew { get; } = contact.IsNewObject;

    public Task SaveAsync(CancellationToken cancellationToken = default)
    {
        store.Save(Entity);
        return Task.CompletedTask;
    }

    public Task DiscardAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
