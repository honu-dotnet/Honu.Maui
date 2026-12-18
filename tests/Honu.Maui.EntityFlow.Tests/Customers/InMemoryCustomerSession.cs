using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

internal sealed class InMemoryCustomerSession(InMemoryCustomerStore store, Customer entity) : IEntityEditSession<Customer>
{
    public Customer Entity { get; private set; } = entity;

    public bool IsNew { get; } = entity.IsNewObject;

    public Task SaveAsync(CancellationToken cancellationToken = default)
    {
        if (Entity.IsNewObject)
        {
            Entity.Id = store.Rows.Count == 0 ? 1 : store.Rows.Max(r => r.Id) + 1;
            store.Rows.Add(Entity.Copy());
        }
        else
        {
            store.Rows.Single(r => r.Id == Entity.Id).Name = Entity.Name;
        }

        if (store.ReplaceEntityOnSave)
        {
            Entity = Entity.Copy();
        }

        return Task.CompletedTask;
    }

    public Task DiscardAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;

    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
}
