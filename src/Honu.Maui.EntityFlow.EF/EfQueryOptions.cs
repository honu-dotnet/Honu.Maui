namespace Honu.Maui.EntityFlow.EF;

/// <summary>
/// How an EF store translates <see cref="EntityQuery"/> onto <c>DbSet&lt;TEntity&gt;</c>.
/// </summary>
public sealed class EfQueryOptions<TEntity> : QueryableQueryOptions<TEntity, EfQueryOptions<TEntity>>
    where TEntity : class, IModelEntity
{
}
