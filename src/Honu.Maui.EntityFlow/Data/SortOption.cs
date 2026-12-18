namespace Honu.Maui.EntityFlow;

/// <summary>
/// A sort order offered by a list: a key understood by the store and a display name.
/// </summary>
/// <param name="Key">
/// Key passed in <see cref="EntityQuery.SortKey"/>.
/// </param>
/// <param name="DisplayName">
/// Text shown to the user.
/// </param>
public sealed record SortOption(string Key, string DisplayName);
