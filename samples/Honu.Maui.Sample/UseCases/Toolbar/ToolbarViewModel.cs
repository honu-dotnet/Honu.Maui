using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Honu.Maui.Toolbar;

namespace Honu.Maui.Sample;

/// <summary>
/// State shown by the toolbar of <see cref="ToolbarPage"/>. The toolbar follows <c>PropertyChanged</c>;
/// <see cref="ToolbarRefreshRequested"/> covers state that does not raise it.
/// </summary>
public sealed class ToolbarViewModel : ObservableObject, IToolbarRefreshTrigger
{
    private bool _isFavourite;
    private int _count;

    public ToolbarViewModel()
    {
        AddCommand = new RelayCommand(() => Count++);
        ToggleHelpCommand = new RelayCommand(ToggleHelp);
    }

    public event EventHandler? ToolbarRefreshRequested;

    public bool IsFavourite { get => _isFavourite; set => SetProperty(ref _isFavourite, value); }

    public int Count
    {
        get => _count;
        set
        {
            if (SetProperty(ref _count, value))
            {
                OnPropertyChanged(nameof(CountText));
            }
        }
    }

    public string CountText => $"Count: {Count}";

    /// <summary>
    /// A property without change notification.
    /// </summary>
    public bool IsHelpOffered { get; private set; } = true;

    public ICommand AddCommand { get; }

    public ICommand ToggleHelpCommand { get; }

    private void ToggleHelp()
    {
        IsHelpOffered = !IsHelpOffered;
        ToolbarRefreshRequested?.Invoke(this, EventArgs.Empty);
    }
}
