using Honu.Maui.EntityFlow;

namespace Honu.Maui.NavigationPageSample;

/// <summary>
/// Sorting and searching of contacts.
/// </summary>
public sealed class ContactQueryOptions : QueryableQueryOptions<Contact, ContactQueryOptions>
{
    public ContactQueryOptions()
    {
        AddSort("name", "Name", q => q.OrderBy(c => c.Name));
        UseSearch((q, text) => q.Where(c => c.Name.Contains(text, StringComparison.CurrentCultureIgnoreCase)));
    }
}
