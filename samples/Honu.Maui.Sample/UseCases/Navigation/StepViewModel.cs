using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Honu.Maui.Navigation;

namespace Honu.Maui.Sample;

/// <summary>
/// Pushes the next page and removes the current one from the stack.
/// </summary>
public sealed class StepViewModel(int number, INavigationService navigation)
{
    public string Title => $"Page {number}";

    public ICommand NextCommand { get; } = new AsyncRelayCommand(() => navigation.PushAsync(
        new StepPage(new StepViewModel(number + 1, navigation)),
        NavigationOptions.Default.UsePagesToRemove(1)));
}
