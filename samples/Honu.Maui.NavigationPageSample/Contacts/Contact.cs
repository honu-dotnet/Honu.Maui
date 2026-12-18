using CommunityToolkit.Mvvm.ComponentModel;
using Honu.Maui.EntityFlow;

namespace Honu.Maui.NavigationPageSample;

/// <summary>
/// The only entity of the sample. Observable, so the edit page knows about unsaved changes.
/// </summary>
public sealed class Contact : ObservableObject, IModelEntity
{
    private string _name = string.Empty;
    private string _phone = string.Empty;

    public int Id { get; set; }

    public string Name { get => _name; set => SetProperty(ref _name, value); }

    public string Phone { get => _phone; set => SetProperty(ref _phone, value); }

    public bool IsNewObject => Id == 0;

    public Contact Copy() => new() { Id = Id, Name = Name, Phone = Phone };
}
