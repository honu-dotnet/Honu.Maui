using CommunityToolkit.Mvvm.ComponentModel;
using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// A product, stored in SQLite with EF Core.
/// </summary>
public sealed class Product : ObservableObject, IModelEntity
{
    private int _id;
    private string _code = string.Empty;
    private string _name = string.Empty;
    private decimal _price;
    private int _position;

    public int Id { get => _id; set => SetProperty(ref _id, value); }

    public string Code { get => _code; set => SetProperty(ref _code, value); }

    public string Name { get => _name; set => SetProperty(ref _name, value); }

    public decimal Price { get => _price; set => SetProperty(ref _price, value); }

    /// <summary>
    /// Place of the product in the order arranged by the user.
    /// </summary>
    public int Position { get => _position; set => SetProperty(ref _position, value); }

    public bool IsNewObject => Id == 0;
}
