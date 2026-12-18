using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Honu.Maui.Navigation;
using Honu.Maui.Popups;

namespace Honu.Maui.Sample;

/// <summary>
/// Logs the lifecycle of its page. The use case keeps the view model, so the log also shows what happened
/// after the page was left.
/// </summary>
public sealed class LifecycleViewModel(INavigationService navigation, IDialogService dialogs) : IPageLifecycleAware
{
    public ObservableCollection<string> Log { get; } = [];

    /// <summary>
    /// Covers the page with another one.
    /// </summary>
    public ICommand CoverCommand { get; } = new AsyncRelayCommand(
        () => navigation.PushAsync(new ContentPage { Title = "Another page" }));

    /// <summary>
    /// Opens a dialog. It logs nothing, because the user has not left the page.
    /// </summary>
    public ICommand DialogCommand { get; } = new AsyncRelayCommand(
        () => dialogs.ShowForResultAsync<int>(new RatingDialog(new RatingViewModel())));

    public Task OnAppearingAsync() => WriteAsync();

    public Task OnAppearedAsync() => WriteAsync();

    public Task OnDisappearingAsync() => WriteAsync();

    public Task OnLoadedAsync() => WriteAsync();

    public Task OnUnloadedAsync() => WriteAsync();

    public Task OnDestroyedAsync() => WriteAsync();

    private Task WriteAsync([CallerMemberName] string callback = "")
    {
        Log.Add($"{DateTime.Now:HH:mm:ss.fff}  {callback}");
        return Task.CompletedTask;
    }
}
