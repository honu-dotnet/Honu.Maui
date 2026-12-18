using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// Keeps applied list filters in the app preferences, so they survive a restart.
/// The default store keeps them only until the app closes.
/// </summary>
public sealed class PreferencesListFilterStore : IListFilterStore
{
    private const string Container = "list-filters";

    public ValueTask SaveAsync(string key, string filterJson, CancellationToken cancellationToken = default)
    {
        Preferences.Default.Set(key, filterJson, Container);
        return ValueTask.CompletedTask;
    }

    public ValueTask<string?> LoadAsync(string key, CancellationToken cancellationToken = default)
        => ValueTask.FromResult(Preferences.Default.Get<string?>(key, null, Container));

    public ValueTask ClearAsync(string key, CancellationToken cancellationToken = default)
    {
        Preferences.Default.Remove(key, Container);
        return ValueTask.CompletedTask;
    }
}
