namespace Honu.Maui.Tests;

/// <summary>
/// In-memory <see cref="INavigation"/>: two lists, no rendering.
/// </summary>
internal sealed class FakeNavigation : INavigation
{
    private readonly List<Page> _stack = [];
    private readonly List<Page> _modal = [];

    public IReadOnlyList<Page> NavigationStack => _stack;

    public IReadOnlyList<Page> ModalStack => _modal;

    public void InsertPageBefore(Page page, Page before) => _stack.Insert(_stack.IndexOf(before), page);

    public Task<Page?> PopAsync() => PopAsync(true);

    public Task<Page?> PopAsync(bool animated)
    {
        if (_stack.Count <= 1)
        {
            return Task.FromResult<Page?>(null);
        }

        var page = _stack[^1];
        _stack.RemoveAt(_stack.Count - 1);
        return Task.FromResult<Page?>(page);
    }

    public Task<Page?> PopModalAsync() => PopModalAsync(true);

    public Task<Page?> PopModalAsync(bool animated)
    {
        if (_modal.Count == 0)
        {
            return Task.FromResult<Page?>(null);
        }

        var page = _modal[^1];
        _modal.RemoveAt(_modal.Count - 1);
        return Task.FromResult<Page?>(page);
    }

    public Task PopToRootAsync() => PopToRootAsync(true);

    public Task PopToRootAsync(bool animated)
    {
        if (_stack.Count > 1)
        {
            _stack.RemoveRange(1, _stack.Count - 1);
        }

        return Task.CompletedTask;
    }

    public Task PushAsync(Page page) => PushAsync(page, true);

    public Task PushAsync(Page page, bool animated)
    {
        _stack.Add(page);
        return Task.CompletedTask;
    }

    public Task PushModalAsync(Page page) => PushModalAsync(page, true);

    public Task PushModalAsync(Page page, bool animated)
    {
        _modal.Add(page);
        return Task.CompletedTask;
    }

    public void RemovePage(Page page) => _stack.Remove(page);
}
