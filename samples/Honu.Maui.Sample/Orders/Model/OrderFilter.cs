using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// Restricts the order list to one customer. Set by <see cref="OrderListViewModel"/>, not by the user.
/// </summary>
public sealed class OrderFilter : IFilterObject
{
    public int CustomerId { get; set; }
}
