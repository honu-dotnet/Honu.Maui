namespace Honu.Maui.EntityFlow;

/// <summary>
/// How a list is opened: identity, prefilter, select mode and what the user may do from it.
/// </summary>
public sealed record ListRequest
{
    /// <summary>
    /// List identity (used e.g. as the key of a stored filter); defaults to the entity type name.
    /// </summary>
    public string? ListViewId { get; init; }

    /// <summary>
    /// Prefilter code handed to the store in <see cref="EntityQuery.PreFilterCode"/>.
    /// </summary>
    public string? PreFilterCode { get; init; }

    /// <summary>
    /// Whether the filter action is offered.
    /// </summary>
    public bool HasFilterActionEnabled { get; init; } = true;

    /// <summary>
    /// Page title; when null the view model's <c>GetPageTitle()</c> is used.
    /// </summary>
    public string? PageTitle { get; init; }

    /// <summary>
    /// Whether tapping an item opens its detail.
    /// </summary>
    public bool CanNavigateToDetail { get; init; } = true;

    /// <summary>
    /// Whether creating a new entity is offered.
    /// </summary>
    public bool IsAddButtonVisible { get; init; } = true;

    /// <summary>
    /// Select mode: tapping selects instead of opening the detail, and the selection is returned to the caller.
    /// </summary>
    public bool IsSelectMode { get; init; }

    /// <summary>
    /// Whether select mode selects several items: tapping toggles an item and Confirm returns the selection.
    /// When false, tapping an item returns it right away and Confirm is not shown. Defaults to true.
    /// </summary>
    public bool AllowMultipleSelection { get; init; } = true;

    /// <summary>
    /// Whether the list reloads when it appears again (back from a detail, an edit or another page), so it
    /// shows saved changes. Skipped when the list was already reloaded while hidden (a filter applied).
    /// Defaults to true.
    /// </summary>
    public bool RefreshOnReappearing { get; init; } = true;

    /// <summary>
    /// Arbitrary data for the list view model.
    /// </summary>
    public IReadOnlyDictionary<string, object> CustomData { get; init; } = new Dictionary<string, object>();

    /// <summary>
    /// Typed access to <see cref="CustomData"/>.
    /// </summary>
    public T? GetCustomData<T>(string key) => CustomData.TryGetValue(key, out var value) && value is T typed ? typed : default;

    /// <summary>
    /// Copy with one more <see cref="CustomData"/> entry.
    /// </summary>
    public ListRequest WithCustomData(string key, object value)
        => this with { CustomData = new Dictionary<string, object>(CustomData) { [key] = value } };
}
