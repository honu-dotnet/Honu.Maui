namespace Honu.Maui.EntityFlow;

/// <summary>
/// Describes a completed save: the saved entity, whether it was new and the edit context it came from.
/// </summary>
public sealed class EntitySavedContext<TEntity>
    where TEntity : class, IModelEntity
{
    /// <summary>
    /// Creates the context of a completed save.
    /// </summary>
    public EntitySavedContext(TEntity entity, bool wasNew, IEditContext editContext)
    {
        Entity = entity;
        WasNew = wasNew;
        EditContext = editContext;
    }

    /// <summary>
    /// The saved entity.
    /// </summary>
    public TEntity Entity { get; }

    /// <summary>
    /// Whether the entity was created by this save.
    /// </summary>
    public bool WasNew { get; }

    /// <summary>
    /// The edit context the save originated from.
    /// </summary>
    public IEditContext EditContext { get; }
}
