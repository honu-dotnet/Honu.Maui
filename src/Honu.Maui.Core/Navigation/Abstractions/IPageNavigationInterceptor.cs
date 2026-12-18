namespace Honu.Maui.Navigation;

/// <summary>
/// Step of the navigation pipeline resolved from DI; runs in <see cref="Order"/> before and after
/// every push. Use it to extend every page, for example with a toolbar item.
/// </summary>
public interface IPageNavigationInterceptor
{
    /// <summary>
    /// Execution order; lower runs first.
    /// </summary>
    int Order => 0;

    /// <summary>
    /// Called before <paramref name="page"/> is pushed.
    /// </summary>
    ValueTask OnBeforePushAsync(Page page, NavigationContext context);

    /// <summary>
    /// Called after <paramref name="page"/> was pushed.
    /// </summary>
    ValueTask OnAfterPushAsync(Page page, NavigationContext context) => ValueTask.CompletedTask;
}
