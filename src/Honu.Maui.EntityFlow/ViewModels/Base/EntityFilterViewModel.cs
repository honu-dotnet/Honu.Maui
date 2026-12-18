using System.Text.Json;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// Filter of a list. The page edits <see cref="FilterInstance"/>, a copy of <see cref="OriginalFilter"/>.
/// Apply stores it as JSON in <see cref="IListFilterStore"/> under <c>ListViewId_FilterType[_scope]</c>,
/// cancel clears it.
/// </summary>
public class EntityFilterViewModel<TEntity, TFilter> : ObservableObject, IEntityFilterViewModel
    where TEntity : class, IModelEntity
    where TFilter : class, IFilterObject, new()
{
    private TFilter _filterInstance = new();
    private TFilter? _originalFilter;
    private bool _isLoaded;

    /// <summary>
    /// Creates the filter view model of <paramref name="listViewModel"/>.
    /// </summary>
    public EntityFilterViewModel(IEntityListViewModel listViewModel, EntityFlowContext context)
    {
        ArgumentNullException.ThrowIfNull(listViewModel);
        ArgumentNullException.ThrowIfNull(context);
        ListViewModel = listViewModel;
        Context = context;
        ApplyFilterCommand = new AsyncRelayCommand(ApplyFilterAsync);
        CancelFilterCommand = new AsyncRelayCommand(CancelFilterAsync);
    }

    /// <inheritdoc />
    public IEntityListViewModel ListViewModel { get; }

    /// <summary>
    /// EntityFlow services.
    /// </summary>
    public EntityFlowContext Context { get; }

    /// <summary>
    /// The filter being edited.
    /// </summary>
    public TFilter FilterInstance
    {
        get => _filterInstance;
        set => SetProperty(ref _filterInstance, value);
    }

    /// <summary>
    /// The stored filter, or null when none is applied.
    /// </summary>
    public TFilter? OriginalFilter
    {
        get => _originalFilter;
        private set
        {
            if (SetProperty(ref _originalFilter, value))
            {
                OnPropertyChanged(nameof(HasFilter));
            }
        }
    }

    /// <inheritdoc />
    public bool HasFilter => OriginalFilter is not null;

    /// <inheritdoc />
    public IFilterObject? FilterObject => OriginalFilter;

    /// <inheritdoc />
    public ICommand ApplyFilterCommand { get; }

    /// <inheritdoc />
    public ICommand CancelFilterCommand { get; }

    /// <summary>
    /// Key of the stored filter.
    /// </summary>
    protected virtual string StoreKey
    {
        get
        {
            var key = ListViewModel.ListViewId + "_" + typeof(TFilter).FullName;
            return Context.Options.FilterStoreScope?.Invoke() is { Length: > 0 } scope ? key + "_" + scope : key;
        }
    }

    /// <inheritdoc />
    public async Task EnsureLoadedAsync()
    {
        if (_isLoaded)
        {
            return;
        }

        _isLoaded = true;
        var json = await Context.FilterStore.LoadAsync(StoreKey).ConfigureAwait(true);
        OriginalFilter = string.IsNullOrEmpty(json) ? null : Deserialize(json);
        FilterInstance = OriginalFilter is null ? new TFilter() : Clone(OriginalFilter);
        InitializeFilter(FilterInstance);
    }

    /// <summary>
    /// Sets defaults on a filter shown on the page.
    /// </summary>
    protected virtual void InitializeFilter(TFilter filter)
    {
    }

    private async Task ApplyFilterAsync()
    {
        OriginalFilter = Clone(FilterInstance);
        await Context.FilterStore.SaveAsync(StoreKey, Serialize(OriginalFilter)).ConfigureAwait(true);
        await CloseAsync().ConfigureAwait(true);
    }

    private async Task CancelFilterAsync()
    {
        OriginalFilter = null;
        FilterInstance = new TFilter();
        InitializeFilter(FilterInstance);
        await Context.FilterStore.ClearAsync(StoreKey).ConfigureAwait(true);
        await CloseAsync().ConfigureAwait(true);
    }

    private async Task CloseAsync()
    {
        if (Context.Navigation.CurrentPage?.BindingContext == this)
        {
            await Context.Navigation.PopAsync().ConfigureAwait(true);
        }

        await ListViewModel.OnFilterChangedAsync(this).ConfigureAwait(true);
    }

    /// <summary>
    /// Serialises a filter.
    /// </summary>
    protected virtual string Serialize(TFilter filter) => JsonSerializer.Serialize(filter);

    /// <summary>
    /// Deserialises a filter.
    /// </summary>
    protected virtual TFilter? Deserialize(string json) => JsonSerializer.Deserialize<TFilter>(json);

    /// <summary>
    /// Deep copy through JSON.
    /// </summary>
    protected TFilter Clone(TFilter filter) => Deserialize(Serialize(filter)) ?? new TFilter();
}
