using System.ComponentModel;

namespace Honu.Maui.Tests;

internal sealed class ToolbarViewModel : INotifyPropertyChanged
{
    private bool _canSave = true;

    public event PropertyChangedEventHandler? PropertyChanged;

    public int Saved { get; private set; }

    public bool CanSave
    {
        get => _canSave;
        set
        {
            _canSave = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CanSave)));
        }
    }

    public Task SaveAsync()
    {
        Saved++;
        return Task.CompletedTask;
    }
}
