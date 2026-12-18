using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

/// <summary>
/// An entity with an optional reference, like the DTOs generated for an OData client.
/// </summary>
public sealed class Gadget : IModelEntity, IIntIdentifiedObject
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Note { get; set; }

    public GadgetState State { get; set; }

    public DateTime? ShippedOn { get; set; }

    public int? CategoryId { get; set; }

    public Product? Category { get; set; }

    public List<Product> Parts { get; set; } = [];

    bool IModelEntity.IsNewObject => Id == 0;
}
