using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class Supplier : IModelEntity, IIntIdentifiedObject
{
    public int Id { get; set; }

    public bool IsNewObject => Id == 0;
}
