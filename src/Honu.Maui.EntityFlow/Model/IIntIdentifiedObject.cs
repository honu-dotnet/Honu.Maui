namespace Honu.Maui.EntityFlow;

/// <summary>
/// An entity identified by an integer key (used by the OData adapter to address the entity).
/// </summary>
public interface IIntIdentifiedObject
{
    /// <summary>
    /// The key.
    /// </summary>
    int Id { get; }
}
