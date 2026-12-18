using System.ComponentModel;

namespace Honu.Maui.Wizard.Tests;

internal sealed class SkipSource : INotifyPropertyChanged
{
    private bool _skipConditional;

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool SkipConditional
    {
        get => _skipConditional;
        set
        {
            if (_skipConditional == value)
            {
                return;
            }

            _skipConditional = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SkipConditional)));
        }
    }
}
