using System.Diagnostics.CodeAnalysis;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// Base class for typed workflow providers: bridges the untyped interface to the typed one and supplies
/// the defaults (detail can be opened, no filter page, after save show the detail).
/// Override them for a custom workflow.
/// </summary>
/// <remarks>
/// Pages can be created directly (<c>new CustomerListPage(new CustomerListViewModel(…))</c>) or, when
/// the provider is constructed with the service provider, through <see cref="CreatePage{TPage, TViewModel}"/>,
/// which injects services into the view model and the page.
/// </remarks>
public abstract class EntityWorkflowProvider<TEntity> : IEntityWorkflowProvider<TEntity>
    where TEntity : class, IModelEntity
{
    private readonly IServiceProvider? _services;

    /// <summary>
    /// Creates a provider that builds its pages itself.
    /// </summary>
    protected EntityWorkflowProvider()
    {
    }

    /// <summary>
    /// Creates a provider that can build pages through <see cref="CreatePage{TPage, TViewModel}"/>.
    /// </summary>
    protected EntityWorkflowProvider(IServiceProvider services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _services = services;
    }

    /// <summary>
    /// The app's service provider.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// The provider was constructed without one.
    /// </exception>
    protected IServiceProvider Services
        => _services ?? throw new InvalidOperationException(
            $"{GetType().Name} was constructed without an IServiceProvider; pass it to the EntityWorkflowProvider<{typeof(TEntity).Name}> constructor.");

    /// <inheritdoc />
    public Type EntityType => typeof(TEntity);

    /// <inheritdoc />
    public abstract Page CreateListPage(ListRequest request);

    /// <inheritdoc />
    public abstract Page CreateDetailPage(TEntity entity);

    /// <inheritdoc />
    public abstract Page CreateEditPage(EditContext<TEntity> context);

    /// <inheritdoc />
    public virtual Page? CreateFilterPage(IEntityListViewModel listViewModel) => null;

    /// <inheritdoc />
    public virtual bool CanOpenDetail(TEntity entity) => true;

    /// <inheritdoc />
    public virtual EditContext<TEntity> CreateEditContext(TEntity? entity)
        => new(entity, entity is null || entity.IsNewObject);

    /// <inheritdoc />
    public virtual AfterSaveAction ResolveAfterSave(EntitySavedContext<TEntity> context) => AfterSaveAction.ShowDetail;

    /// <summary>
    /// Creates <typeparamref name="TViewModel"/> and then <typeparamref name="TPage"/> with
    /// <see cref="ActivatorUtilities"/>. Constructor parameters come from <paramref name="args"/> (matched
    /// by type: the <see cref="ListRequest"/>, the entity, the <see cref="EditContext{TEntity}"/>, the list
    /// view model) and from the container (the store, <see cref="EntityFlowContext"/>, any app service).
    /// The page receives the view model. Neither has to be registered.
    /// </summary>
    /// <example>
    /// <code>
    /// public override Page CreateListPage(ListRequest request) => CreatePage&lt;CustomerListPage, CustomerListViewModel&gt;(request);
    /// </code>
    /// </example>
    protected TPage CreatePage<
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TPage,
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TViewModel>(params object[] args)
        where TPage : Page
        where TViewModel : class
    {
        ArgumentNullException.ThrowIfNull(args);
        var viewModel = ActivatorUtilities.CreateInstance<TViewModel>(Services, args);
        return ActivatorUtilities.CreateInstance<TPage>(Services, viewModel);
    }

    Page IEntityWorkflowProvider.CreateDetailPage(IModelEntity entity) => CreateDetailPage(Cast(entity));

    Page IEntityWorkflowProvider.CreateEditPage(IEditContext context)
        => context is EditContext<TEntity> typed
            ? CreateEditPage(typed)
            : CreateEditPage(new EditContext<TEntity>(context.Model is null ? null : Cast(context.Model), context.IsNew));

    bool IEntityWorkflowProvider.CanOpenDetail(IModelEntity entity) => CanOpenDetail(Cast(entity));

    private static TEntity Cast(IModelEntity entity)
        => entity as TEntity ?? throw new ArgumentException($"Expected {typeof(TEntity).Name}, got {entity.GetType().Name}.", nameof(entity));
}
