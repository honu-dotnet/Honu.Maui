using System.Reflection;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// What <see cref="EntityFlowContract.Verify"/> checks.
/// </summary>
public sealed class EntityFlowContractOptions
{
    private readonly Dictionary<Type, Func<object?>> _entityFactories = [];

    internal HashSet<Type> RequiredEntityTypes { get; } = [];

    internal HashSet<Type> IgnoredEntityTypes { get; } = [];

    /// <summary>
    /// Create the provider's pages and check their view models. Default true.
    /// </summary>
    public bool CreatePages { get; set; } = true;

    /// <summary>
    /// Requires a provider for every public, non-abstract <see cref="IModelEntity"/> class in <paramref name="assembly"/>.
    /// </summary>
    public EntityFlowContractOptions RequireProvidersFor(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);

        foreach (var type in assembly.GetExportedTypes().Where(t => t is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false } && typeof(IModelEntity).IsAssignableFrom(t)))
        {
            RequiredEntityTypes.Add(type);
        }

        return this;
    }

    /// <summary>
    /// Requires a provider for <typeparamref name="TEntity"/>.
    /// </summary>
    public EntityFlowContractOptions RequireProviderFor<TEntity>()
        where TEntity : class, IModelEntity
    {
        RequiredEntityTypes.Add(typeof(TEntity));
        return this;
    }

    /// <summary>
    /// Skips <typeparamref name="TEntity"/> (for example an entity reached only as a child of another).
    /// </summary>
    public EntityFlowContractOptions Ignore<TEntity>()
        where TEntity : class, IModelEntity
    {
        IgnoredEntityTypes.Add(typeof(TEntity));
        return this;
    }

    /// <summary>
    /// Supplies an instance for the detail page and the edit page of an existing entity. Without it a
    /// public parameterless constructor is used; entities without one (XPO) skip those two pages.
    /// </summary>
    public EntityFlowContractOptions UseEntity<TEntity>(Func<TEntity> factory)
        where TEntity : class, IModelEntity
    {
        ArgumentNullException.ThrowIfNull(factory);
        _entityFactories[typeof(TEntity)] = factory;
        return this;
    }

    internal TEntity? CreateEntity<TEntity>()
        where TEntity : class, IModelEntity
    {
        if (_entityFactories.TryGetValue(typeof(TEntity), out var factory))
        {
            return (TEntity?)factory();
        }

        return typeof(TEntity).GetConstructor(Type.EmptyTypes) is not null ? Activator.CreateInstance<TEntity>() : null;
    }
}
