namespace Honu.Maui.Navigation;

/// <summary>
/// Completes a navigate-for-result and removes the page that produced it.
/// </summary>
internal sealed class NavigationResultHandle<T>(NavigationService owner, Page page, TaskCompletionSource<NavigationResult<T>> completion)
    : INavigationResultHandle<T>
{
    public Task CompleteAsync(T value)
    {
        completion.TrySetResult(NavigationResult<T>.Confirmed(value));
        return LeaveAsync();
    }

    public Task CancelAsync()
    {
        completion.TrySetResult(NavigationResult<T>.Cancelled);
        return LeaveAsync();
    }

    private async Task LeaveAsync()
    {
        var navigation = owner.Host.Navigation;
        if (ReferenceEquals(navigation.NavigationStack.LastOrDefault(), page))
        {
            await owner.PopAsync().ConfigureAwait(true);
        }
        else if (navigation.NavigationStack.Contains(page))
        {
            owner.RemovePages([page]);
        }
    }
}
