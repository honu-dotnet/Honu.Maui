using Honu.Maui.Navigation;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// Default <see cref="IEntityFlowNavigator"/>. A detail opens a new flow; an edit joins the flow of the
/// page it was opened from (the detail) or opens its own (create). Completing the edit removes the pages
/// of that flow.
/// </summary>
public sealed class EntityFlowNavigator : IEntityFlowNavigator
{
    /// <summary>
    /// Creates the navigator.
    /// </summary>
    public EntityFlowNavigator(INavigationService navigation, IEntityWorkflowRegistry registry)
    {
        Navigation = navigation;
        Registry = registry;
    }

    internal INavigationService Navigation { get; }

    internal IEntityWorkflowRegistry Registry { get; }

    /// <inheritdoc />
    public async Task<Page> CreateRootListPageAsync<TEntity>(ListRequest? request = null)
        where TEntity : class, IModelEntity
    {
        var page = Registry.GetProvider<TEntity>().CreateListPage(request ?? new ListRequest());
        await Navigation.PrepareRootPageAsync(page).ConfigureAwait(true);
        return page;
    }

    /// <inheritdoc />
    public Page CreateRootListPage<TEntity>(ListRequest? request = null)
        where TEntity : class, IModelEntity
    {
        var page = Registry.GetProvider<TEntity>().CreateListPage(request ?? new ListRequest());
        var prepare = Navigation.PrepareRootPageAsync(page);

        if (prepare.IsCompleted)
        {
            prepare.GetAwaiter().GetResult();
        }
        else
        {
            Observe(prepare);
        }

        return page;
    }

    /// <inheritdoc />
    public Task OpenListAsync<TEntity>(ListRequest? request = null)
        where TEntity : class, IModelEntity
        => Navigation.PushAsync(Registry.GetProvider<TEntity>().CreateListPage(request ?? new ListRequest()));

    /// <inheritdoc />
    public Task OpenDetailAsync<TEntity>(TEntity entity)
        where TEntity : class, IModelEntity
    {
        ArgumentNullException.ThrowIfNull(entity);
        var provider = Registry.GetProvider<TEntity>();

        if (!provider.CanOpenDetail(entity))
        {
            throw new InvalidOperationException("Unable to navigate to this object!");
        }

        var page = provider.CreateDetailPage(entity);
        EntityFlowPage.SetFlowId(page, Guid.NewGuid());
        return Navigation.PushAsync(page);
    }

    /// <inheritdoc />
    public Task OpenDetailAsync(IModelEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);
        var type = entity.GetType();

        while (type is not null && !Registry.IsSupported(type))
        {
            type = type.BaseType;
        }

        if (type is null)
        {
            throw new InvalidOperationException($"No EntityFlow provider is registered for {entity.GetType().Name}.");
        }

        var provider = Registry.GetProvider(type);

        if (!provider.CanOpenDetail(entity))
        {
            throw new InvalidOperationException("Unable to navigate to this object!");
        }

        var page = provider.CreateDetailPage(entity);
        EntityFlowPage.SetFlowId(page, Guid.NewGuid());
        return Navigation.PushAsync(page);
    }

    /// <inheritdoc />
    public Task OpenEditAsync<TEntity>(TEntity entity)
        where TEntity : class, IModelEntity
    {
        ArgumentNullException.ThrowIfNull(entity);
        var provider = Registry.GetProvider<TEntity>();
        var page = provider.CreateEditPage(provider.CreateEditContext(entity));
        EntityFlowPage.SetFlowId(page, FlowIdOfDetail(entity) ?? Guid.NewGuid());
        return Navigation.PushAsync(page);
    }

    /// <inheritdoc />
    public Task CreateAsync<TEntity>(EditContext<TEntity>? context = null)
        where TEntity : class, IModelEntity
    {
        var provider = Registry.GetProvider<TEntity>();
        var page = provider.CreateEditPage(context ?? provider.CreateEditContext(null));
        EntityFlowPage.SetFlowId(page, Guid.NewGuid());
        return Navigation.PushAsync(page);
    }

    /// <inheritdoc />
    public async Task CompleteEditAsync<TEntity>(EntitySavedContext<TEntity> context)
        where TEntity : class, IModelEntity
    {
        ArgumentNullException.ThrowIfNull(context);
        var provider = Registry.GetProvider<TEntity>();
        var current = Navigation.CurrentPage;
        var flowPages = FlowPages(current);
        var action = provider.ResolveAfterSave(context);

        switch (action.Kind)
        {
            case AfterSaveActionKind.ShowDetail:
                var detail = provider.CreateDetailPage(context.Entity);
                EntityFlowPage.SetFlowId(detail, Guid.NewGuid());
                await Navigation.PushAsync(detail, NavigationOptions.Default.UseReplacePages(flowPages)).ConfigureAwait(true);
                break;

            case AfterSaveActionKind.ShowPage:
                await Navigation.PushAsync(action.Page!, NavigationOptions.Default.UseReplacePages(flowPages)).ConfigureAwait(true);
                break;

            case AfterSaveActionKind.GoBack:
                if (current is not null && ReferenceEquals(Navigation.NavigationStack.LastOrDefault(), current))
                {
                    await Navigation.PopAsync().ConfigureAwait(true);
                }

                break;
        }
    }

    /// <inheritdoc />
    public Task<NavigationResult<IReadOnlyList<TEntity>>> SelectAsync<TEntity>(ListRequest? request = null)
        where TEntity : class, IModelEntity
    {
        var selectRequest = (request ?? new ListRequest()) with { IsSelectMode = true };
        var page = Registry.GetProvider<TEntity>().CreateListPage(selectRequest);
        return Navigation.PushForResultAsync<IReadOnlyList<TEntity>>(page);
    }

    /// <inheritdoc />
    public async Task<NavigationResult<TEntity>> SelectOneAsync<TEntity>(ListRequest? request = null)
        where TEntity : class, IModelEntity
    {
        var singleRequest = (request ?? new ListRequest()) with { AllowMultipleSelection = false };
        var result = await SelectAsync<TEntity>(singleRequest).ConfigureAwait(true);

        return result.IsConfirmed && result.Value?.FirstOrDefault() is { } entity
            ? NavigationResult<TEntity>.Confirmed(entity)
            : NavigationResult<TEntity>.Cancelled;
    }

    /// <inheritdoc />
    public Page? CreateFilterPage<TEntity>(IEntityListViewModel listViewModel)
        where TEntity : class, IModelEntity
        => Registry.GetProvider<TEntity>().CreateFilterPage(listViewModel);

    /// <inheritdoc />
    public Task OpenFilterAsync(Page filterPage) => Navigation.PushAsync(filterPage);

    private static async void Observe(Task task) => await task.ConfigureAwait(true);

    /// <summary>
    /// The flow of the current page when it is the detail of <paramref name="entity"/>. The detail of another entity
    /// is not part of the edit and has to stay after the save.
    /// </summary>
    private Guid? FlowIdOfDetail(IModelEntity entity)
        => Navigation.CurrentPage is { BindingContext: IEntityDetailViewModel { Entity: { } shown } } page && shown.Equals(entity)
            ? EntityFlowPage.GetFlowId(page)
            : null;

    private List<Page> FlowPages(Page? current)
    {
        if (current is null)
        {
            return [];
        }

        if (EntityFlowPage.GetFlowId(current) is not Guid flowId)
        {
            return [current];
        }

        return Navigation.NavigationStack.Where(p => EntityFlowPage.GetFlowId(p) == flowId).ToList();
    }
}
