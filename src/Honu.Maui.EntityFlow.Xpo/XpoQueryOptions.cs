namespace Honu.Maui.EntityFlow.Xpo;

/// <summary>
/// How an XPO store translates <see cref="EntityQuery"/> onto <c>XPQuery&lt;TEntity&gt;</c>.
/// </summary>
public sealed class XpoQueryOptions<TEntity> : QueryableQueryOptions<TEntity, XpoQueryOptions<TEntity>>
    where TEntity : class, IModelEntity
{
}
