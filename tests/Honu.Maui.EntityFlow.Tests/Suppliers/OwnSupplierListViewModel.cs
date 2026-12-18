using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

/// <summary>
/// An app's own list view model: implements the contract without the EntityFlow base class.
/// </summary>
public sealed class OwnSupplierListViewModel(ListRequest? request) : ObservableObject, IEntityListViewModel
{
    private bool _isBusy;

    public string ListViewId => "own-suppliers";

    public string PageTitle => "Suppliers";

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    public bool IsSelectMode => request?.IsSelectMode ?? false;

    public bool AllowMultipleSelection => false;

    public bool IsFilterEnabled => false;

    public bool HasFilter => false;

    public ICommand FilterCommand { get; } = new Command(() => { });

    public bool IsSortEnabled => false;

    public ICommand SortCommand { get; } = new Command(() => { });

    public bool IsAddButtonVisible => false;

    public ICommand AddCommand { get; } = new Command(() => { });

    public ICommand ReloadListViewCommand { get; } = new Command(() => { });

    public ICommand ConfirmSelectionCommand { get; } = new Command(() => { });

    public IList<object> SelectedItems { get; } = [];

    public ICommand SelectionChanged { get; } = new Command(() => { });

    public ICommand SearchCommand { get; } = new Command(() => { });

    public Task OnFilterChangedAsync(IEntityFilterViewModel filterViewModel) => Task.CompletedTask;
}
