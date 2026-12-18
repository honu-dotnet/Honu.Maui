namespace Honu.Maui.EntityFlow;

/// <summary>
/// Technology-neutral list query translated by each adapter: search, sort, filter, prefilter and paging.
/// </summary>
public sealed record EntityQuery
{
    /// <summary>
    /// Free-text search.
    /// </summary>
    public string? SearchText { get; init; }

    /// <summary>
    /// Key of the selected <see cref="SortOption"/>.
    /// </summary>
    public string? SortKey { get; init; }

    /// <summary>
    /// User filter.
    /// </summary>
    public IFilterObject? Filter { get; init; }

    /// <summary>
    /// Code of an adapter-defined prefilter.
    /// </summary>
    public string? PreFilterCode { get; init; }

    /// <summary>
    /// Number of entities to skip.
    /// </summary>
    public int Skip { get; init; }

    /// <summary>
    /// Maximum number of entities to return.
    /// </summary>
    public int Take { get; init; } = 20;
}
