namespace Honu.Maui.EntityFlow;

/// <summary>
/// Provider lookup by entity type. Registering two providers for one type throws;
/// an unregistered type gets a provider that refuses every page.
/// </summary>
public sealed class EntityWorkflowRegistry : IEntityWorkflowRegistry
{
    private readonly Dictionary<Type, IEntityWorkflowProvider> _providers = [];

    /// <summary>
    /// Creates the registry from the registered providers.
    /// </summary>
    public EntityWorkflowRegistry(IEnumerable<IEntityWorkflowProvider> providers)
    {
        foreach (var provider in providers)
        {
            if (!_providers.TryAdd(provider.EntityType, provider))
            {
                throw new ArgumentException(
                    $"Provider for type {provider.EntityType.Name} was already registered! Please, review your code.");
            }
        }
    }

    internal IReadOnlyCollection<IEntityWorkflowProvider> Providers => _providers.Values;

    /// <inheritdoc />
    public IEntityWorkflowProvider GetProvider(Type entityType)
        => _providers.TryGetValue(entityType, out var provider) ? provider : new UnsupportedWorkflowProvider(entityType);

    /// <inheritdoc />
    public IEntityWorkflowProvider<TEntity> GetProvider<TEntity>()
        where TEntity : class, IModelEntity
    {
        if (!_providers.TryGetValue(typeof(TEntity), out var provider))
        {
            return new UnsupportedWorkflowProvider<TEntity>();
        }

        return provider as IEntityWorkflowProvider<TEntity>
            ?? throw new InvalidOperationException(
                $"Provider {provider.GetType().Name} for {typeof(TEntity).Name} does not implement IEntityWorkflowProvider<{typeof(TEntity).Name}>.");
    }

    /// <inheritdoc />
    public bool IsSupported(Type entityType) => _providers.ContainsKey(entityType);
}
