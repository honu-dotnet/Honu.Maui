namespace Honu.Maui.Navigation;

/// <summary>
/// Optional contract on a binding context that receives the result handle when its page is pushed
/// for a result.
/// </summary>
public interface IAcceptsNavigationResult<T>
{
    /// <summary>
    /// Receives the handle used to complete or cancel the navigation.
    /// </summary>
    void SetResultHandle(INavigationResultHandle<T> handle);
}
