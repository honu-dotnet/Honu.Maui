namespace Honu.Maui.Navigation;

/// <summary>
/// Context of one push, passed to the interceptors.
/// </summary>
public sealed class NavigationContext
{
    /// <summary>
    /// Creates a context for one push.
    /// </summary>
    public NavigationContext(INavigation navigation, NavigationOptions options, bool isForResult)
    {
        Navigation = navigation;
        Options = options;
        IsForResult = isForResult;
    }

    /// <summary>
    /// The MAUI navigation the page is pushed onto.
    /// </summary>
    public INavigation Navigation { get; }

    /// <summary>
    /// Options of the push.
    /// </summary>
    public NavigationOptions Options { get; }

    /// <summary>
    /// Whether the page is pushed for a result.
    /// </summary>
    public bool IsForResult { get; }

    /// <summary>
    /// Per-push scratch space shared by interceptors.
    /// </summary>
    public IDictionary<string, object?> Items { get; } = new Dictionary<string, object?>();
}
