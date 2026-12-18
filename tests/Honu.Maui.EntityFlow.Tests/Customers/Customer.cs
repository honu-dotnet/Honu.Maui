using System.ComponentModel;
using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class Customer : IModelEntity, IIntIdentifiedObject, INotifyPropertyChanged
{
    private string _name = string.Empty;

    public int Id { get; set; }

    public string Name
    {
        get => _name;
        set
        {
            if (_name != value)
            {
                _name = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
            }
        }
    }

    public bool IsNewObject => Id == 0;

    public event PropertyChangedEventHandler? PropertyChanged;

    public Customer Copy() => new() { Id = Id, Name = Name };
}
