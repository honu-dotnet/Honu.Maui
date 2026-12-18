using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class CustomerFilter : IFilterObject
{
    public string? NameStartsWith { get; set; }
}
