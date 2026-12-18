using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class ProductFilter : IFilterObject
{
    public string? Prefix { get; set; }
}
