using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// Filter of the customer list, stored as JSON.
/// </summary>
public sealed class CustomerFilter : IFilterObject
{
    public string? City { get; set; }

    public bool OnlyActive { get; set; }
}
