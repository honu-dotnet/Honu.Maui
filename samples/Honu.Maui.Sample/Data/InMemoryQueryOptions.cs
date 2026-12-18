using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// The query translation of the XPO and EF adapters, applied to an in-memory list.
/// </summary>
public sealed class InMemoryQueryOptions<TEntity> : QueryableQueryOptions<TEntity, InMemoryQueryOptions<TEntity>>
    where TEntity : class, IModelEntity
{
}
