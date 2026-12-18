using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// Opens order pages for one customer: the list showing only their orders and a prefilled new order.
/// </summary>
public static class CustomerOrders
{
    private const string CustomerKey = "customer";

    /// <summary>
    /// List of the customer's orders. The customer travels in <see cref="ListRequest.CustomData"/>.
    /// </summary>
    public static ListRequest Request(Customer customer)
        => new ListRequest { PageTitle = $"Orders of {customer.Name}" }.WithCustomData(CustomerKey, customer);

    /// <summary>
    /// The customer the list was opened for, or null for the list of all orders.
    /// </summary>
    public static Customer? GetCustomer(ListRequest request) => request.GetCustomData<Customer>(CustomerKey);

    /// <summary>
    /// A new order of the customer. The store creates the order itself;
    /// <see cref="OrderEditViewModel"/> copies the customer from this template.
    /// </summary>
    public static EditContext<Order> NewOrder(Customer customer)
    {
        var template = new Order();
        template.SetCustomer(customer);
        return new EditContext<Order>(template, isNew: true);
    }
}
