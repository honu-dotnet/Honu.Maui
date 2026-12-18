namespace Honu.Maui.EntityFlow;

/// <summary>
/// Typed edit context implementing <see cref="IEditContext"/>; typed code casts <see cref="IEditContext.Model"/>,
/// not the context.
/// </summary>
public sealed class EditContext<TEntity> : IEditContext
    where TEntity : class, IModelEntity
{
    /// <summary>
    /// Creates a context for <paramref name="model"/>.
    /// </summary>
    /// <exception cref="ArgumentNullException">
    /// <paramref name="model"/> is null and <paramref name="isNew"/> is false: there is nothing to edit.
    /// </exception>
    public EditContext(TEntity? model, bool isNew)
    {
        if (!isNew)
        {
            ArgumentNullException.ThrowIfNull(model);
        }

        Model = model;
        IsNew = isNew;
    }

    /// <summary>
    /// The entity under edit. For a new entity either <see langword="null"/> or a template with the values to start
    /// with; stores create an empty entity and do not read the template, so the edit view model copies the values in
    /// <c>OnInitializeAsync</c>.
    /// </summary>
    public TEntity? Model { get; }

    /// <inheritdoc />
    public bool IsNew { get; }

    /// <inheritdoc />
    public Type EntityType => typeof(TEntity);

    IModelEntity? IEditContext.Model => Model;
}
