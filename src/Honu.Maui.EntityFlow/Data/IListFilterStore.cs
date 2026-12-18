namespace Honu.Maui.EntityFlow;

/// <summary>
/// Persists applied list filters as JSON, keyed per list.
/// The default <see cref="InMemoryListFilterStore"/> lives for the app session; apps register their own for durability.
/// </summary>
public interface IListFilterStore
{
    /// <summary>
    /// Saves the filter JSON under <paramref name="key"/>.
    /// </summary>
    ValueTask SaveAsync(string key, string filterJson, CancellationToken cancellationToken = default);

    /// <summary>
    /// Loads the filter JSON stored under <paramref name="key"/>, or null.
    /// </summary>
    ValueTask<string?> LoadAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the filter stored under <paramref name="key"/>.
    /// </summary>
    ValueTask ClearAsync(string key, CancellationToken cancellationToken = default);
}
