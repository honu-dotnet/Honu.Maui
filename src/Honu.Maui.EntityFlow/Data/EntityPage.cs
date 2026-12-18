namespace Honu.Maui.EntityFlow;

/// <summary>
/// One page of a list query.
/// </summary>
/// <param name="Items">
/// The entities of this page.
/// </param>
/// <param name="HasMore">
/// Whether another page exists.
/// </param>
/// <param name="TotalCount">
/// Total number of matching entities, when the store knows it.
/// </param>
/// <param name="IsOfflineCopy">
/// Whether the items come from the offline cache (see <see cref="IEntityCache"/>) because the data source
/// could not be reached; such a page holds what has been cached, not what the query would return online.
/// </param>
public sealed record EntityPage<TEntity>(IReadOnlyList<TEntity> Items, bool HasMore, long? TotalCount = null, bool IsOfflineCopy = false);
