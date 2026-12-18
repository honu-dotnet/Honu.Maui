namespace Honu.Maui.Toolbar;

/// <summary>
/// Optional contract for a binding context that requests a toolbar rebuild explicitly, beyond
/// <see cref="System.ComponentModel.INotifyPropertyChanged"/>.
/// </summary>
public interface IToolbarRefreshTrigger
{
    /// <summary>
    /// Raised when the toolbar of the page should be re-evaluated.
    /// </summary>
    event EventHandler? ToolbarRefreshRequested;
}
