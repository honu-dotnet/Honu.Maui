namespace Honu.Maui.Navigation;

/// <summary>
/// Optional contract on a binding context that may veto leaving its page (e.g. a dirty edit form).
/// Enforced by the navigation host.
/// </summary>
public interface IBackNavigationGuard
{
    /// <summary>
    /// Returns whether the page may be left.
    /// </summary>
    ValueTask<bool> CanLeaveAsync();
}
