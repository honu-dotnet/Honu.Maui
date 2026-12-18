using Honu.Maui.Navigation;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// Opens the pages of the entity workflow: list, detail, edit, create, select and filter.
/// </summary>
public interface IEntityFlowNavigator
{
    /// <summary>
    /// Creates the list page of <typeparamref name="TEntity"/> as a root page (not pushed), prepared by the navigation pipeline.
    /// </summary>
    Task<Page> CreateRootListPageAsync<TEntity>(ListRequest? request = null)
        where TEntity : class, IModelEntity;

    /// <summary>
    /// Synchronous form of <see cref="CreateRootListPageAsync{TEntity}"/> for places that cannot await,
    /// such as Shell tabs or <c>Application.CreateWindow</c>. Interceptors that complete asynchronously
    /// finish after the page is returned.
    /// </summary>
    Page CreateRootListPage<TEntity>(ListRequest? request = null)
        where TEntity : class, IModelEntity;

    /// <summary>
    /// Opens the list of <typeparamref name="TEntity"/>.
    /// </summary>
    Task OpenListAsync<TEntity>(ListRequest? request = null)
        where TEntity : class, IModelEntity;

    /// <summary>
    /// Opens the detail of <paramref name="entity"/>; throws when the provider refuses it.
    /// </summary>
    Task OpenDetailAsync<TEntity>(TEntity entity)
        where TEntity : class, IModelEntity;

    /// <summary>
    /// Opens the detail of an entity whose type is known only at run time (a control showing a related
    /// entity). The provider is looked up by the runtime type, then its base types (ORM proxies).
    /// Throws when no provider is registered or the provider refuses the entity.
    /// </summary>
    Task OpenDetailAsync(IModelEntity entity);

    /// <summary>
    /// Opens the edit page of <paramref name="entity"/>. When the current page is the detail of the same instance,
    /// the edit joins its flow and saving replaces both pages; any other page stays.
    /// </summary>
    Task OpenEditAsync<TEntity>(TEntity entity)
        where TEntity : class, IModelEntity;

    /// <summary>
    /// Opens the edit page for a new <typeparamref name="TEntity"/>; <paramref name="context"/> defaults to the provider's.
    /// </summary>
    Task CreateAsync<TEntity>(EditContext<TEntity>? context = null)
        where TEntity : class, IModelEntity;

    /// <summary>
    /// Removes the pages of the completed edit flow and applies the provider's <see cref="AfterSaveAction"/>.
    /// </summary>
    Task CompleteEditAsync<TEntity>(EntitySavedContext<TEntity> context)
        where TEntity : class, IModelEntity;

    /// <summary>
    /// Opens the list in select mode and returns the selected entities, or a cancelled result.
    /// </summary>
    Task<NavigationResult<IReadOnlyList<TEntity>>> SelectAsync<TEntity>(ListRequest? request = null)
        where TEntity : class, IModelEntity;

    /// <summary>
    /// Opens the list to select a single entity: tapping an item returns it. Cancelled when the user goes back.
    /// </summary>
    Task<NavigationResult<TEntity>> SelectOneAsync<TEntity>(ListRequest? request = null)
        where TEntity : class, IModelEntity;

    /// <summary>
    /// Creates the filter page of a list, or null when the provider has none.
    /// </summary>
    Page? CreateFilterPage<TEntity>(IEntityListViewModel listViewModel)
        where TEntity : class, IModelEntity;

    /// <summary>
    /// Opens a filter page.
    /// </summary>
    Task OpenFilterAsync(Page filterPage);
}
