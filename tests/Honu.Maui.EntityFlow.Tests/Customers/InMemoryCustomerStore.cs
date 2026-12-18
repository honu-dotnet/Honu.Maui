using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

/// <summary>
/// In-memory store: sessions edit copies, save writes them back.
/// </summary>
public sealed class InMemoryCustomerStore : IEntityStore<Customer>
{
    public List<Customer> Rows { get; } = [];

    public List<EntityQuery> Queries { get; } = [];

    public Exception? FailWith { get; set; }

    /// <summary>
    /// When set, pages are marked as offline copies.
    /// </summary>
    public bool Offline { get; set; }

    /// <summary>
    /// When set, a saved session holds a new instance, like the OData one.
    /// </summary>
    public bool ReplaceEntityOnSave { get; set; }

    /// <summary>
    /// When set, queries wait for it after computing their page.
    /// </summary>
    public TaskCompletionSource? Gate { get; set; }

    public IReadOnlyList<SortOption> SortOptions { get; } = [new("name", "By name"), new("name_desc", "By name descending")];

    public async Task<EntityPage<Customer>> QueryAsync(EntityQuery query, CancellationToken cancellationToken = default)
    {
        if (FailWith is not null)
        {
            throw FailWith;
        }

        Queries.Add(query);
        IEnumerable<Customer> rows = Rows;

        if (!string.IsNullOrEmpty(query.SearchText))
        {
            rows = rows.Where(r => r.Name.Contains(query.SearchText, StringComparison.OrdinalIgnoreCase));
        }

        if (query.Filter is CustomerFilter { NameStartsWith: { Length: > 0 } prefix })
        {
            rows = rows.Where(r => r.Name.StartsWith(prefix, StringComparison.OrdinalIgnoreCase));
        }

        rows = query.SortKey == "name_desc" ? rows.OrderByDescending(r => r.Name) : rows.OrderBy(r => r.Name);
        var all = rows.ToList();
        var page = all.Skip(query.Skip).Take(query.Take).Select(r => r.Copy()).ToList();
        var result = new EntityPage<Customer>(page, query.Skip + page.Count < all.Count, all.Count, Offline);

        if (Gate is { } gate)
        {
            await gate.Task.ConfigureAwait(true);
        }

        return result;
    }

    /// <summary>
    /// When set, opening a detail waits for cancellation (a service that does not answer).
    /// </summary>
    public bool HangOnBeginEdit { get; set; }

    public async Task<IEntityEditSession<Customer>> BeginEditAsync(IEditContext context, CancellationToken cancellationToken = default)
    {
        if (HangOnBeginEdit)
        {
            await Task.Delay(Timeout.Infinite, cancellationToken).ConfigureAwait(true);
        }

        var entity = context.IsNew || context.Model is not Customer existing
            ? new Customer()
            : Rows.Single(r => r.Id == existing.Id).Copy();
        return new InMemoryCustomerSession(this, entity);
    }

    public Task<Customer?> ReloadAsync(Customer entity, CancellationToken cancellationToken = default)
        => Task.FromResult(Rows.SingleOrDefault(r => r.Id == entity.Id)?.Copy());
}
