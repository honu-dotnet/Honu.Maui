namespace Honu.Maui.EntityFlow;

/// <summary>
/// Untyped description of what is being edited, so edit pages can be opened from untyped code.
/// </summary>
public interface IEditContext
{
    /// <summary>
    /// The entity under edit. For a new entity either <see langword="null"/> or a template with the values to start
    /// with; stores create an empty entity and do not read the template, so the edit view model copies the values in
    /// <c>OnInitializeAsync</c>.
    /// </summary>
    IModelEntity? Model { get; }

    /// <summary>
    /// Whether the edit creates a new entity.
    /// </summary>
    bool IsNew { get; }

    /// <summary>
    /// The entity type being edited.
    /// </summary>
    Type EntityType { get; }
}
