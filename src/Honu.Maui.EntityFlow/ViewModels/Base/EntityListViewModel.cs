using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Honu.Maui.Navigation;
using Microsoft.Extensions.Logging;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// Paged list of <typeparamref name="TEntity"/> over <see cref="IEntityStore{TEntity}"/>, with search,
/// sort, filter, add and select mode.
/// </summary>
public abstract class EntityListViewModel<TEntity> : EntityViewModelBase, IEntityListViewModel, IAcceptsNavigationResult<IReadOnlyList<TEntity>>
    where TEntity : class, IModelEntity
{
    private bool _isReloading;
    private int _itemThreshold = 1;
    private long? _itemTotalCount;
    private SortOption? _selectedSortOption;
    private bool _hasMore = true;
    private int _generation;
    private CancellationTokenSource? _loadCts;
    private bool _isHidden;
    private bool _reloadedWhileHidden;
    private INavigationResultHandle<IReadOnlyList<TEntity>>? _resultHandle;
    private IReadOnlyList<SortOption>? _sortOptions;
    private bool _isOfflineCopy;

    /// <summary>
    /// Creates the list view model.
    /// </summary>
    protected EntityListViewModel(IEntityStore<TEntity> store, EntityFlowContext context, ListRequest? request = null)
        : base(context)
    {
        ArgumentNullException.ThrowIfNull(store);
        Store = store;
        Request = request ?? new ListRequest();
        ShouldReInitializeOnAppearing = false;

        LoadItems = new AsyncRelayCommand(HandleLoadItems);
        ItemThresholdReached = new AsyncRelayCommand(HandleItemThresholdReached);
        ReloadListViewCommand = new AsyncRelayCommand(ReloadListViewCommandHandler);
        SelectionChanged = new AsyncRelayCommand<TEntity?>(OnSelectionChangedCore);
        SearchCommand = new AsyncRelayCommand<object?>(SearchCommandHandler);
        SortCommand = new AsyncRelayCommand(SortCommandHandler);
        FilterCommand = new AsyncRelayCommand(FilterCommandHandler);
        AddCommand = new AsyncRelayCommand(AddCommandHandler);
        ConfirmSelectionCommand = new AsyncRelayCommand(ConfirmSelectionCore);
    }

    /// <summary>
    /// Data access.
    /// </summary>
    public IEntityStore<TEntity> Store { get; }

    /// <summary>
    /// How the list was opened.
    /// </summary>
    public ListRequest Request { get; }

    /// <summary>
    /// Loaded items.
    /// </summary>
    public ObservableCollection<TEntity> Items { get; } = [];

    /// <summary>
    /// Selected items in select mode; bind <c>CollectionView.SelectedItems</c> here.
    /// </summary>
    public ObservableCollection<object> SelectedItems { get; } = [];

    /// <inheritdoc />
    IList<object> IEntityListViewModel.SelectedItems => SelectedItems;

    /// <inheritdoc />
    ICommand IEntityListViewModel.SelectionChanged => SelectionChanged;

    /// <inheritdoc />
    ICommand IEntityListViewModel.SearchCommand => SearchCommand;

    /// <summary>
    /// Remaining items threshold for <c>CollectionView</c>: 1 while more items exist, -1 at the end.
    /// </summary>
    public int ItemThreshold
    {
        get => _itemThreshold;
        set => SetProperty(ref _itemThreshold, value);
    }

    /// <summary>
    /// Pull-to-refresh state.
    /// </summary>
    public bool IsReloading
    {
        get => _isReloading;
        set => SetProperty(ref _isReloading, value);
    }

    /// <summary>
    /// Total number of items when the store reports it.
    /// </summary>
    public long? ItemTotalCount
    {
        get => _itemTotalCount;
        protected set => SetProperty(ref _itemTotalCount, value);
    }

    /// <summary>
    /// Whether the items shown come from the offline cache because the data source could not be reached
    /// (<see cref="EntityPage{TEntity}.IsOfflineCopy"/>); they are what has been cached, not what the query
    /// would return online. Reset by every reload.
    /// </summary>
    public bool IsOfflineCopy
    {
        get => _isOfflineCopy;
        protected set => SetProperty(ref _isOfflineCopy, value);
    }

    /// <summary>
    /// Items per page.
    /// </summary>
    public virtual int PageSize => Context.Options.PageSize;

    /// <summary>
    /// Loads the next page.
    /// </summary>
    public IAsyncRelayCommand LoadItems { get; }

    /// <summary>
    /// Loads the next page when the remaining items threshold is reached.
    /// </summary>
    public IAsyncRelayCommand ItemThresholdReached { get; }

    /// <inheritdoc />
    public ICommand ReloadListViewCommand { get; }

    /// <summary>
    /// Opens the detail of the tapped item (or selects it in select mode).
    /// </summary>
    public IAsyncRelayCommand<TEntity?> SelectionChanged { get; }

    /// <summary>
    /// Searches; the parameter is the search text.
    /// </summary>
    public IAsyncRelayCommand<object?> SearchCommand { get; }

    /// <inheritdoc />
    public ICommand SortCommand { get; }

    /// <inheritdoc />
    public ICommand FilterCommand { get; }

    /// <inheritdoc />
    public ICommand AddCommand { get; }

    /// <inheritdoc />
    public ICommand ConfirmSelectionCommand { get; }

    /// <summary>
    /// Current search text.
    /// </summary>
    public string? SearchString { get; protected set; }

    /// <summary>
    /// Current sort option; the first option is the default.
    /// </summary>
    public SortOption? SelectedSortOption
    {
        get => _selectedSortOption ??= SortOptions.FirstOrDefault();
        set => SetProperty(ref _selectedSortOption, value);
    }

    /// <summary>
    /// Sort options offered by the sort command.
    /// </summary>
    public IReadOnlyList<SortOption> SortOptions => _sortOptions ??= GetSortOptions();

    /// <summary>
    /// Filter view model loaded from the stored filter, or null when the provider has no filter page.
    /// </summary>
    public IEntityFilterViewModel? FilterViewModel { get; private set; }

    /// <inheritdoc />
    public string ListViewId => Request.ListViewId ?? typeof(TEntity).Name + "_" + Request.PreFilterCode;

    /// <inheritdoc />
    public string PageTitle => Request.PageTitle ?? GetPageTitle();

    /// <inheritdoc />
    public bool IsSelectMode => Request.IsSelectMode;

    /// <inheritdoc />
    public bool AllowMultipleSelection => Request.AllowMultipleSelection;

    /// <inheritdoc />
    public virtual bool IsFilterEnabled => Request.HasFilterActionEnabled && FilterViewModel is not null;

    /// <inheritdoc />
    public bool HasFilter => FilterViewModel?.HasFilter ?? false;

    /// <inheritdoc />
    public virtual bool IsSortEnabled => SortOptions.Count > 0;

    /// <inheritdoc />
    public virtual bool IsAddButtonVisible => Request.IsAddButtonVisible;

    /// <summary>
    /// Sort options; default <see cref="IEntityStore{TEntity}.SortOptions"/>.
    /// </summary>
    protected virtual IReadOnlyList<SortOption> GetSortOptions() => Store.SortOptions;

    /// <summary>
    /// Page title when the request has none; default the entity type name.
    /// </summary>
    protected virtual string GetPageTitle() => typeof(TEntity).Name;

    /// <summary>
    /// Whether tapping an item opens its detail.
    /// </summary>
    protected virtual bool CanNavigateToDetail() => Request.CanNavigateToDetail;

    /// <summary>
    /// Edit context of the add command; default the provider's.
    /// </summary>
    public virtual EditContext<TEntity>? CreateEntityEditContext() => null;

    /// <summary>
    /// Builds the store query of one page.
    /// </summary>
    protected virtual EntityQuery BuildQuery(int skip, int take) => new()
    {
        SearchText = SearchString,
        SortKey = SelectedSortOption?.Key,
        Filter = FilterViewModel?.HasFilter == true ? FilterViewModel.FilterObject : null,
        PreFilterCode = Request.PreFilterCode,
        Skip = skip,
        Take = take,
    };

    /// <inheritdoc />
    void IAcceptsNavigationResult<IReadOnlyList<TEntity>>.SetResultHandle(INavigationResultHandle<IReadOnlyList<TEntity>> handle)
        => _resultHandle = handle;

    /// <inheritdoc />
    protected override async Task OnInitializeAsync(CancellationToken cancellationToken)
    {
        await LoadFilterViewModelAsync().ConfigureAwait(true);
        await ReloadListViewCommandHandler().ConfigureAwait(true);
    }

    /// <inheritdoc />
    /// <remarks>
    /// Reloads the list when it appears again and <see cref="ListRequest.RefreshOnReappearing"/> is set.
    /// </remarks>
    public override async Task OnAppearingAsync()
    {
        var reappearing = HasAppearedBefore;
        var reload = reappearing && _isHidden && Request.RefreshOnReappearing && !_reloadedWhileHidden;
        _isHidden = false;
        _reloadedWhileHidden = false;

        await base.OnAppearingAsync().ConfigureAwait(true);

        if (reload)
        {
            await ReloadListViewCommandHandler().ConfigureAwait(true);
        }
    }

    /// <inheritdoc />
    public override Task OnDisappearingAsync()
    {
        _isHidden = true;
        _reloadedWhileHidden = false;
        return base.OnDisappearingAsync();
    }

    /// <summary>
    /// Resets paging state.
    /// </summary>
    public virtual void InitInfiniteScrolling()
    {
        IsReloading = false;
        ItemThreshold = 1;
        IsBusy = false;
        _hasMore = true;
    }

    /// <summary>
    /// Whether another page should be loaded.
    /// </summary>
    public virtual bool ShouldLoadMore() => _hasMore;

    /// <summary>
    /// Clears the list and loads the first page.
    /// </summary>
    public async Task ReloadListViewCommandHandler()
    {
        try
        {
            // A reload supersedes a load still in flight (pull-to-refresh, search or sort while scrolling):
            // its results are dropped, so the first page is never appended twice.
            _generation++;
            _loadCts?.Cancel();
            _reloadedWhileHidden = _isHidden;
            Items.Clear();
            ItemTotalCount = null;
            IsOfflineCopy = false;
            InitInfiniteScrolling();
            await HandleLoadItems().ConfigureAwait(true);
        }
        finally
        {
            IsReloading = false;
        }
    }

    /// <summary>
    /// Loads the next page.
    /// </summary>
    public Task HandleItemThresholdReached() => HandleLoadItems();

    /// <summary>
    /// Loads the next page unless a load is running or the end was reached.
    /// </summary>
    public async Task HandleLoadItems()
    {
        if (IsBusy || !ShouldLoadMore() || LifeTimeCts.IsCancellationRequested)
        {
            return;
        }

        var generation = _generation;
        using var cts = CancellationTokenSource.CreateLinkedTokenSource(LifeTimeCts.Token);
        _loadCts = cts;
        IsBusy = true;

        try
        {
            ItemThreshold = 1;
            var page = await OnLoadMoreItems(cts.Token).ConfigureAwait(true);

            if (generation != _generation)
            {
                return;
            }

            _hasMore = page.HasMore;
            ItemTotalCount = page.TotalCount ?? ItemTotalCount;
            if (page.IsOfflineCopy)
            {
                IsOfflineCopy = true;
            }

            foreach (var item in page.Items)
            {
                Items.Add(item);
            }

            ItemThreshold = ShouldLoadMore() ? 1 : -1;
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
        }
        catch (Exception ex) when (generation == _generation)
        {
            Logger.LogError(ex, "Loading items of {ListViewId} failed.", ListViewId);
            ItemThreshold = -1;
            await HandleErrorAsync(ex).ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            Logger.LogDebug(ex, "A superseded load of {ListViewId} failed.", ListViewId);
        }
        finally
        {
            if (ReferenceEquals(_loadCts, cts))
            {
                _loadCts = null;
            }

            if (generation == _generation)
            {
                IsBusy = false;
            }
        }
    }

    /// <summary>
    /// Queries the next page (from <c>Items.Count</c>) from the store.
    /// </summary>
    protected virtual Task<EntityPage<TEntity>> OnLoadMoreItems(CancellationToken cancellationToken)
        => Store.QueryAsync(BuildQuery(Items.Count, PageSize), cancellationToken);

    private Task OnSelectionChangedCore(TEntity? item) => item is null ? Task.CompletedTask : OnSelectionChanged(item);

    /// <summary>
    /// Opens the detail of <paramref name="item"/>; in select mode toggles its selection, or returns it
    /// right away when <see cref="AllowMultipleSelection"/> is false.
    /// </summary>
    public virtual async Task OnSelectionChanged(TEntity item)
    {
        if (IsSelectMode)
        {
            if (!AllowMultipleSelection)
            {
                SelectedItems.Clear();
                SelectedItems.Add(item);
                await ConfirmSelectionCore().ConfigureAwait(true);
                return;
            }

            if (!SelectedItems.Remove(item))
            {
                SelectedItems.Add(item);
            }

            return;
        }

        if (!CanNavigateToDetail() || Context.Navigation.IsNavigating)
        {
            return;
        }

        try
        {
            await Navigator.OpenDetailAsync(item).ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Opening the detail from {ListViewId} failed.", ListViewId);
            await HandleErrorAsync(ex).ConfigureAwait(true);
        }
    }

    /// <summary>
    /// Searches for <paramref name="searchString"/> and reloads.
    /// </summary>
    protected virtual async Task SearchCommandHandler(object? searchString)
    {
        SearchString = searchString as string;
        await ReloadListViewCommandHandler().ConfigureAwait(true);
    }

    private async Task SortCommandHandler()
    {
        var texts = Context.Options.Texts;
        var result = await Context.Dialogs
            .ChooseAsync(texts.SortTitle, texts.Cancel, SortOptions.Select(o => o.DisplayName).ToList())
            .ConfigureAwait(true);

        if (string.IsNullOrEmpty(result))
        {
            return;
        }

        SelectedSortOption = SortOptions.FirstOrDefault(o => o.DisplayName == result);
        await ReloadListViewCommandHandler().ConfigureAwait(true);
    }

    private async Task FilterCommandHandler()
    {
        var page = Navigator.CreateFilterPage<TEntity>(this);

        if (page is null)
        {
            return;
        }

        if (page.BindingContext is IEntityFilterViewModel filterViewModel)
        {
            await filterViewModel.EnsureLoadedAsync().ConfigureAwait(true);
        }

        await Navigator.OpenFilterAsync(page).ConfigureAwait(true);
    }

    /// <summary>
    /// Opens the edit page of a new entity.
    /// </summary>
    public virtual async Task AddCommandHandler()
    {
        if (Context.Navigation.IsNavigating)
        {
            return;
        }

        try
        {
            await Navigator.CreateAsync(CreateEntityEditContext()).ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Creating a new {Entity} failed.", typeof(TEntity).Name);
            await HandleErrorAsync(ex).ConfigureAwait(true);
        }
    }

    private async Task ConfirmSelectionCore()
    {
        var result = await OnConfirmSelection().ConfigureAwait(true);

        if (_resultHandle is not null)
        {
            await _resultHandle.CompleteAsync(result).ConfigureAwait(true);
        }
    }

    /// <summary>
    /// Result of select mode; default the selected items.
    /// </summary>
    protected virtual Task<IReadOnlyList<TEntity>> OnConfirmSelection()
        => Task.FromResult<IReadOnlyList<TEntity>>(SelectedItems.OfType<TEntity>().ToList());

    /// <inheritdoc />
    public async Task OnFilterChangedAsync(IEntityFilterViewModel filterViewModel)
    {
        ArgumentNullException.ThrowIfNull(filterViewModel);
        FilterViewModel = filterViewModel;
        OnPropertyChanged(nameof(FilterViewModel));
        OnPropertyChanged(nameof(HasFilter));
        OnPropertyChanged(nameof(IsFilterEnabled));
        await ReloadListViewCommandHandler().ConfigureAwait(true);
    }

    private async Task LoadFilterViewModelAsync()
    {
        if (FilterViewModel is not null || !Request.HasFilterActionEnabled)
        {
            return;
        }

        var page = Navigator.CreateFilterPage<TEntity>(this);

        if (page?.BindingContext is IEntityFilterViewModel filterViewModel)
        {
            await filterViewModel.EnsureLoadedAsync().ConfigureAwait(true);
            FilterViewModel = filterViewModel;
        }
    }

    /// <inheritdoc />
    protected override ValueTask OnDestroyedCoreAsync() => DisposeIfNeededAsync(Store);
}
