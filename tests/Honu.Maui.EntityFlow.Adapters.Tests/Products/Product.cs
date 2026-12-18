using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class Product : IModelEntity, IIntIdentifiedObject
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public bool Active { get; set; } = true;

    public bool IsNewObject => Id == 0;
}
