namespace Honu.Maui.EntityFlow;

/// <summary>
/// Looks up workflow providers by entity type.
/// </summary>
public interface IEntityWorkflowRegistry
{
    /// <summary>
    /// Returns the provider for <paramref name="entityType"/>, or a fallback that reports the type as unsupported.
    /// </summary>
    IEntityWorkflowProvider GetProvider(Type entityType);

    /// <summary>
    /// Returns the typed provider for <typeparamref name="TEntity"/>, or a fallback that reports the type as unsupported.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The registered provider does not implement <see cref="IEntityWorkflowProvider{TEntity}"/>.
    /// </exception>
    IEntityWorkflowProvider<TEntity> GetProvider<TEntity>()
        where TEntity : class, IModelEntity;

    /// <summary>
    /// Returns whether a provider is registered for <paramref name="entityType"/>.
    /// </summary>
    bool IsSupported(Type entityType);
}
