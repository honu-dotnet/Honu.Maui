namespace Honu.Maui.Tests;

/// <summary>
/// Host over <see cref="FakeNavigation"/>, recording guards and whether they were suppressed.
/// </summary>
internal sealed class FakeNavigationHost : Honu.Maui.Navigation.INavigationHost
{
    private int _suppressed;

    public FakeNavigation Fake { get; } = new();

    public Dictionary<Page, Func<ValueTask<bool>>> Guards { get; } = [];

    public INavigation Navigation => Fake;

    public bool IsSuppressed => _suppressed > 0;

    public Task PushAsync(Page page, bool animate) => Fake.PushAsync(page, animate);

    public Task PopAsync(bool animate) => Fake.PopAsync(animate);

    public Task PushModalAsync(Page page, bool animate) => Fake.PushModalAsync(page, animate);

    public Task PopModalAsync(bool animate) => Fake.PopModalAsync(animate);

    public void RemovePage(Page page) => Fake.RemovePage(page);

    public void AttachBackGuard(Page page, Func<ValueTask<bool>> canLeave) => Guards[page] = canLeave;

    public IDisposable SuppressBackGuards()
    {
        _suppressed++;
        return new ActionScope(() => _suppressed--);
    }

    /// <summary>
    /// Simulates a user pressing back: consults the guard, then pops.
    /// </summary>
    public async Task<bool> UserBackAsync()
    {
        var top = Fake.NavigationStack[^1];
        if (Guards.TryGetValue(top, out var guard) && !await guard())
        {
            return false;
        }

        await Fake.PopAsync(true);
        return true;
    }
}
