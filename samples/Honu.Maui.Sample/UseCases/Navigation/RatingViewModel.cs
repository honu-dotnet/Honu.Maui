using CommunityToolkit.Mvvm.Input;
using Honu.Maui.Navigation;

namespace Honu.Maui.Sample;

/// <summary>
/// Returns a number to whoever pushed the page. The navigation service hands over the result handle;
/// completing it also closes the page.
/// </summary>
public sealed class RatingViewModel : IAcceptsNavigationResult<int>
{
    private INavigationResultHandle<int>? _result;

    public RatingViewModel()
        => RateCommand = new AsyncRelayCommand<int>(rating => _result?.CompleteAsync(rating) ?? Task.CompletedTask);

    public IReadOnlyList<int> Ratings { get; } = new[] { 1, 2, 3, 4, 5 };

    public IAsyncRelayCommand<int> RateCommand { get; }

    public void SetResultHandle(INavigationResultHandle<int> handle) => _result = handle;
}
