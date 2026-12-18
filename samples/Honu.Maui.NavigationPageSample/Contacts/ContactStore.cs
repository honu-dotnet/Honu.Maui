using Honu.Maui.EntityFlow;

namespace Honu.Maui.NavigationPageSample;

/// <summary>
/// Contacts in memory; they are gone when the app ends. Hands out copies, so an edit changes the list only
/// when it is saved.
/// </summary>
public sealed class ContactStore : IEntityStore<Contact>
{
    private readonly ContactQueryOptions _options = new();

    private readonly List<Contact> _contacts = Enumerable.Range(1, 60)
        .Select(i => new Contact { Id = i, Name = $"Contact {i:00}", Phone = $"+1 202 555 01{i:00}" })
        .ToList();

    public IReadOnlyList<SortOption> SortOptions => _options.SortOptions;

    public Task<EntityPage<Contact>> QueryAsync(EntityQuery query, CancellationToken cancellationToken = default)
    {
        var contacts = _contacts.AsQueryable();
        var total = _options.ApplyFilters(contacts, query).Count();
        var items = _options.Apply(contacts, query).Select(c => c.Copy()).ToList();
        return Task.FromResult(new EntityPage<Contact>(items, query.Skip + items.Count < total, total));
    }

    public Task<Contact?> ReloadAsync(Contact entity, CancellationToken cancellationToken = default)
        => Task.FromResult(_contacts.Find(c => c.Id == entity.Id)?.Copy());

    public async Task<IEntityEditSession<Contact>> BeginEditAsync(IEditContext context, CancellationToken cancellationToken = default)
    {
        var contact = context.Model is Contact existing
            ? await ReloadAsync(existing, cancellationToken).ConfigureAwait(true)
                ?? throw new InvalidOperationException("The contact no longer exists.")
            : new Contact();
        return new ContactEditSession(this, contact);
    }

    internal void Save(Contact contact)
    {
        if (contact.IsNewObject)
        {
            contact.Id = _contacts.Max(c => c.Id) + 1;
            _contacts.Add(contact.Copy());
        }
        else
        {
            _contacts[_contacts.FindIndex(c => c.Id == contact.Id)] = contact.Copy();
        }
    }
}
