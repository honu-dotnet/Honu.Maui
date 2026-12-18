using CommunityToolkit.Mvvm.ComponentModel;
using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// A customer. Observable, so the edit page knows about unsaved changes.
/// </summary>
public sealed class Customer : ObservableObject, IModelEntity, IIntIdentifiedObject, ICopyable<Customer>
{
    private int _id;
    private string _name = string.Empty;
    private string _email = string.Empty;
    private string _phone = string.Empty;
    private string _web = string.Empty;
    private string _city = string.Empty;
    private bool _isActive = true;

    public int Id { get => _id; set => SetProperty(ref _id, value); }

    public string Name { get => _name; set => SetProperty(ref _name, value); }

    public string Email { get => _email; set => SetProperty(ref _email, value); }

    public string Phone { get => _phone; set => SetProperty(ref _phone, value); }

    public string Web { get => _web; set => SetProperty(ref _web, value); }

    public string City { get => _city; set => SetProperty(ref _city, value); }

    public bool IsActive { get => _isActive; set => SetProperty(ref _isActive, value); }

    public bool IsNewObject => Id == 0;

    public void SetId(int id) => Id = id;

    public Customer Copy() => new()
    {
        Id = Id,
        Name = Name,
        Email = Email,
        Phone = Phone,
        Web = Web,
        City = City,
        IsActive = IsActive,
    };
}
