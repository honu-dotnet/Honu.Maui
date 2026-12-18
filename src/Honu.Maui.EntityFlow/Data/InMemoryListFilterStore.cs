using System.Collections.Concurrent;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// Default <see cref="IListFilterStore"/>: keeps filters in memory for the app session.
/// </summary>
public sealed class InMemoryListFilterStore : IListFilterStore
{
    private readonly ConcurrentDictionary<string, string> _filters = new();

    /// <inheritdoc />
    public ValueTask SaveAsync(string key, string filterJson, CancellationToken cancellationToken = default)
    {
        _filters[key] = filterJson;
        return ValueTask.CompletedTask;
    }

    /// <inheritdoc />
    public ValueTask<string?> LoadAsync(string key, CancellationToken cancellationToken = default)
        => ValueTask.FromResult(_filters.TryGetValue(key, out var json) ? json : null);

    /// <inheritdoc />
    public ValueTask ClearAsync(string key, CancellationToken cancellationToken = default)
    {
        _filters.TryRemove(key, out _);
        return ValueTask.CompletedTask;
    }
}
