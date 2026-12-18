using CommunityToolkit.Mvvm.ComponentModel;
using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// An order of a customer.
/// </summary>
public sealed class Order : ObservableObject, IModelEntity, IIntIdentifiedObject, ICopyable<Order>
{
    private int _id;
    private string _number = string.Empty;
    private int? _customerId;
    private string _customerName = string.Empty;
    private string _deliveryAddress = string.Empty;
    private decimal _total;
    private DateTime _date = DateTime.Today;

    public int Id { get => _id; set => SetProperty(ref _id, value); }

    public string Number { get => _number; set => SetProperty(ref _number, value); }

    public int? CustomerId { get => _customerId; set => SetProperty(ref _customerId, value); }

    public string CustomerName { get => _customerName; set => SetProperty(ref _customerName, value); }

    /// <summary>
    /// Where the order goes; empty when the customer collects it.
    /// </summary>
    public string DeliveryAddress { get => _deliveryAddress; set => SetProperty(ref _deliveryAddress, value); }

    public decimal Total { get => _total; set => SetProperty(ref _total, value); }

    public DateTime Date { get => _date; set => SetProperty(ref _date, value); }

    public bool IsNewObject => Id == 0;

    public void SetId(int id) => Id = id;

    public void SetCustomer(Customer customer)
    {
        CustomerId = customer.Id;
        CustomerName = customer.Name;
    }

    public Order Copy() => new()
    {
        Id = Id,
        Number = Number,
        CustomerId = CustomerId,
        CustomerName = CustomerName,
        DeliveryAddress = DeliveryAddress,
        Total = Total,
        Date = Date,
    };
}
