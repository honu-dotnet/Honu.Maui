using System.ComponentModel;

namespace Honu.Maui.EntityFlow.Controls;

/// <summary>
/// The list of an <see cref="EntityListViewModel{TEntity}"/> in the binding context: a search bar, the
/// record count, a busy indicator and a pull-to-refresh <see cref="CollectionView"/> that loads the next
/// page near the end. A tap opens the detail; select mode selects several items or returns the tapped one. Only
/// <see cref="ItemTemplate"/> is required.
/// </summary>
/// <remarks>
/// The view model's members are bound by name (<c>Items</c>, <c>ItemThreshold</c>, <c>ItemThresholdReached</c>,
/// <c>IsReloading</c>, <c>ReloadListViewCommand</c>, <c>IsBusy</c>, <c>ItemTotalCount</c>, <c>IsOfflineCopy</c>), because the
/// entity type is not known to the control.
/// </remarks>
public class EntityListView : ContentView
{
    /// <summary>
    /// Bindable property for <see cref="ItemTemplate"/>.
    /// </summary>
    public static readonly BindableProperty ItemTemplateProperty = BindableProperty.Create(
        nameof(ItemTemplate), typeof(DataTemplate), typeof(EntityListView),
        propertyChanged: (b, _, n) => ((EntityListView)b).CollectionView.ItemTemplate = (DataTemplate?)n);

    /// <summary>
    /// Bindable property for <see cref="EmptyView"/>.
    /// </summary>
    public static readonly BindableProperty EmptyViewProperty = BindableProperty.Create(
        nameof(EmptyView), typeof(object), typeof(EntityListView), propertyChanged: (b, _, _) => ((EntityListView)b).UpdateEmptyView());

    /// <summary>
    /// Bindable property for <see cref="ShowSearch"/>.
    /// </summary>
    public static readonly BindableProperty ShowSearchProperty = BindableProperty.Create(
        nameof(ShowSearch), typeof(bool), typeof(EntityListView), true,
        propertyChanged: (b, _, n) => ((EntityListView)b).SearchBar.IsVisible = (bool)n);

    /// <summary>
    /// Bindable property for <see cref="SearchPlaceholder"/>.
    /// </summary>
    public static readonly BindableProperty SearchPlaceholderProperty = BindableProperty.Create(
        nameof(SearchPlaceholder), typeof(string), typeof(EntityListView), "Search",
        propertyChanged: (b, _, n) => ((EntityListView)b).SearchBar.Placeholder = (string?)n);

    /// <summary>
    /// Bindable property for <see cref="ShowCount"/>.
    /// </summary>
    public static readonly BindableProperty ShowCountProperty = BindableProperty.Create(
        nameof(ShowCount), typeof(bool), typeof(EntityListView), true,
        propertyChanged: (b, _, n) => ((EntityListView)b).CountLabel.IsVisible = (bool)n);

    /// <summary>
    /// Bindable property for <see cref="CountFormat"/>.
    /// </summary>
    public static readonly BindableProperty CountFormatProperty = BindableProperty.Create(
        nameof(CountFormat), typeof(string), typeof(EntityListView), "{0} records",
        propertyChanged: (b, _, _) => ((EntityListView)b).BindCount());

    /// <summary>
    /// Bindable property for <see cref="OfflineText"/>.
    /// </summary>
    public static readonly BindableProperty OfflineTextProperty = BindableProperty.Create(
        nameof(OfflineText), typeof(string), typeof(EntityListView), "Offline – showing saved records",
        propertyChanged: (b, _, n) => ((EntityListView)b).OfflineLabel.Text = (string?)n);

    private IEntityListViewModel? _viewModel;

    /// <summary>
    /// Creates the list.
    /// </summary>
    public EntityListView()
    {
        SearchBar = new SearchBar { Placeholder = SearchPlaceholder };
        SearchBar.SearchButtonPressed += async (_, _) => await SearchAsync(SearchBar.Text).ConfigureAwait(true);
        SearchBar.TextChanged += async (_, e) =>
        {
            if (string.IsNullOrEmpty(e.NewTextValue) && !string.IsNullOrEmpty(e.OldTextValue))
            {
                await SearchAsync(null).ConfigureAwait(true);
            }
        };

        CountLabel = new Label { Margin = new Thickness(16, 0, 16, 4), FontSize = 12, TextColor = Colors.Gray, StyleClass = ["HonuListCount"] };
        BindCount();

        BusyIndicator = new ActivityIndicator { HeightRequest = 16, WidthRequest = 16, Margin = new Thickness(16, 0), HorizontalOptions = LayoutOptions.End };
        BusyIndicator.SetBinding(ActivityIndicator.IsRunningProperty, new Binding("IsBusy"));
        BusyIndicator.SetBinding(IsVisibleProperty, new Binding("IsBusy"));

        // Since MAUI 11 the default KeepItemsInView scrolls to the first item whenever items are added, so loading
        // the next page would throw the user back to the top.
        CollectionView = new CollectionView { ItemsUpdatingScrollMode = ItemsUpdatingScrollMode.KeepScrollOffset };
        CollectionView.SetBinding(ItemsView.ItemsSourceProperty, new Binding("Items"));
        CollectionView.SetBinding(ItemsView.RemainingItemsThresholdProperty, new Binding("ItemThreshold"));
        CollectionView.SetBinding(ItemsView.RemainingItemsThresholdReachedCommandProperty, new Binding("ItemThresholdReached"));
        CollectionView.SelectionChanged += OnSelectionChanged;

        // The busy indicator stays outside the list: a CollectionView footer that appears while the first
        // page loads makes Android anchor the list and scroll past the first items.
        RefreshView = new RefreshView { Content = CollectionView };
        RefreshView.SetBinding(RefreshView.IsRefreshingProperty, new Binding("IsReloading"));
        RefreshView.SetBinding(RefreshView.CommandProperty, new Binding("ReloadListViewCommand"));

        OfflineLabel = new Label
        {
            Text = OfflineText,
            Margin = new Thickness(16, 4),
            FontSize = 12,
            TextColor = Colors.DarkOrange,
            StyleClass = ["HonuListOffline"],
            IsVisible = false,
        };
        OfflineLabel.SetBinding(IsVisibleProperty, new Binding("IsOfflineCopy") { FallbackValue = false });

        var grid = new Grid { RowDefinitions = [new(GridLength.Auto), new(GridLength.Auto), new(GridLength.Auto), new(GridLength.Star)] };
        grid.Add(SearchBar, 0, 0);
        grid.Add(OfflineLabel, 0, 1);
        grid.Add(CountLabel, 0, 2);
        grid.Add(BusyIndicator, 0, 2);
        grid.Add(RefreshView, 0, 3);
        Content = grid;
    }

    /// <summary>
    /// Template of one item (required).
    /// </summary>
    public DataTemplate? ItemTemplate
    {
        get => (DataTemplate?)GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    /// <summary>
    /// Shown when the list is empty and not loading (a view or a string).
    /// </summary>
    public object? EmptyView
    {
        get => GetValue(EmptyViewProperty);
        set => SetValue(EmptyViewProperty, value);
    }

    /// <summary>
    /// Whether the search bar is shown. Default true.
    /// </summary>
    public bool ShowSearch
    {
        get => (bool)GetValue(ShowSearchProperty);
        set => SetValue(ShowSearchProperty, value);
    }

    /// <summary>
    /// Search bar placeholder.
    /// </summary>
    public string? SearchPlaceholder
    {
        get => (string?)GetValue(SearchPlaceholderProperty);
        set => SetValue(SearchPlaceholderProperty, value);
    }

    /// <summary>
    /// Whether the record count is shown (when the store reports it). Default true.
    /// </summary>
    public bool ShowCount
    {
        get => (bool)GetValue(ShowCountProperty);
        set => SetValue(ShowCountProperty, value);
    }

    /// <summary>
    /// Format of the record count; <c>{0}</c> is the count.
    /// </summary>
    public string CountFormat
    {
        get => (string)GetValue(CountFormatProperty);
        set => SetValue(CountFormatProperty, value);
    }

    /// <summary>
    /// Notice shown while the list shows offline copies (<c>IsOfflineCopy</c> of the view model).
    /// </summary>
    public string? OfflineText
    {
        get => (string?)GetValue(OfflineTextProperty);
        set => SetValue(OfflineTextProperty, value);
    }

    /// <summary>
    /// The search bar.
    /// </summary>
    public SearchBar SearchBar { get; }

    /// <summary>
    /// The offline notice.
    /// </summary>
    public Label OfflineLabel { get; }

    /// <summary>
    /// The record count label.
    /// </summary>
    public Label CountLabel { get; }

    /// <summary>
    /// The busy indicator.
    /// </summary>
    public ActivityIndicator BusyIndicator { get; }

    /// <summary>
    /// The pull-to-refresh container of <see cref="CollectionView"/>.
    /// </summary>
    public RefreshView RefreshView { get; }

    /// <summary>
    /// The list.
    /// </summary>
    public CollectionView CollectionView { get; }

    /// <summary>
    /// Services used instead of the handler's (tests).
    /// </summary>
    internal IServiceProvider? Services { get; set; }

    /// <inheritdoc />
    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();

        if (_viewModel is INotifyPropertyChanged oldNotify)
        {
            oldNotify.PropertyChanged -= OnViewModelPropertyChanged;
        }

        _viewModel = BindingContext as IEntityListViewModel;

        if (_viewModel is INotifyPropertyChanged notify)
        {
            notify.PropertyChanged += OnViewModelPropertyChanged;
        }

        CollectionView.SelectionMode = _viewModel is { IsSelectMode: true, AllowMultipleSelection: true } ? SelectionMode.Multiple : SelectionMode.Single;
        UpdateEmptyView();
    }

    /// <summary>
    /// Handles a selection change of <see cref="CollectionView"/>.
    /// </summary>
    internal async Task OnSelectionChangedAsync(IReadOnlyList<object> currentSelection)
    {
        if (_viewModel is not { } viewModel)
        {
            return;
        }

        if (viewModel is { IsSelectMode: true, AllowMultipleSelection: true })
        {
            viewModel.SelectedItems.Clear();

            foreach (var item in currentSelection)
            {
                viewModel.SelectedItems.Add(item);
            }

            return;
        }

        if (currentSelection.Count == 0)
        {
            return;
        }

        var tapped = currentSelection[0];

        // Clear first, so tapping the same item again after coming back opens it again.
        CollectionView.SelectedItem = null;

        try
        {
            await ControlServices.ExecuteAsync(viewModel.SelectionChanged, tapped).ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            await ControlServices.ReportAsync(this, ControlServices.Resolve(this, Services), ex).ConfigureAwait(true);
        }
    }

    private async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
        => await OnSelectionChangedAsync(e.CurrentSelection).ConfigureAwait(true);

    private async Task SearchAsync(string? text)
    {
        if (_viewModel is null)
        {
            return;
        }

        try
        {
            await ControlServices.ExecuteAsync(_viewModel.SearchCommand, string.IsNullOrWhiteSpace(text) ? null : text).ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            await ControlServices.ReportAsync(this, ControlServices.Resolve(this, Services), ex).ConfigureAwait(true);
        }
    }

    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(IEntityListViewModel.IsBusy) or null or "")
        {
            UpdateEmptyView();
        }
    }

    // No "empty" message while the first page loads.
    private void UpdateEmptyView()
        => CollectionView.EmptyView = _viewModel is { IsBusy: true } ? null : EmptyView;

    private void BindCount()
        => CountLabel.SetBinding(Label.TextProperty, new Binding("ItemTotalCount", stringFormat: CountFormat) { TargetNullValue = string.Empty });
}
