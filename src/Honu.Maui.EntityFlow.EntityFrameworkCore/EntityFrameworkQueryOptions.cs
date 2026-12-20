namespace Honu.Maui.EntityFlow.EntityFrameworkCore;

/// <summary>
/// How an EF store translates <see cref="EntityQuery"/> onto <c>DbSet&lt;TEntity&gt;</c>.
/// </summary>
public sealed class EntityFrameworkQueryOptions<TEntity> : QueryableQueryOptions<TEntity, EntityFrameworkQueryOptions<TEntity>>
    where TEntity : class, IModelEntity
{
}
