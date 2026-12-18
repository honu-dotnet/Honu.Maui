using Honu.Maui.EntityFlow;
using Honu.Maui.EntityFlow.Controls;

namespace Honu.Maui.Tests;

public class EntityListViewTests
{
    [Fact]
    public async Task Tap_opens_the_detail_and_clears_the_selection()
    {
        var f = new Fixture();
        var vm = await f.OpenListAsync();
        var view = new EntityListView { BindingContext = vm, Services = f.Services };

        Assert.Same(vm.Items, view.CollectionView.ItemsSource);
        Assert.Equal(SelectionMode.Single, view.CollectionView.SelectionMode);

        await view.OnSelectionChangedAsync([vm.Items[1]]);

        var detail = Assert.IsType<CustomerDetailViewModel>(f.Top.BindingContext);
        Assert.Equal(vm.Items[1].Id, detail.ModelInstance.Id);
        Assert.Null(view.CollectionView.SelectedItem);
    }

    [Fact]
    public async Task Select_mode_keeps_the_selected_items_in_sync()
    {
        var f = new Fixture();
        var vm = await f.OpenListAsync(new ListRequest { IsSelectMode = true });
        var view = new EntityListView { BindingContext = vm, Services = f.Services };

        Assert.Equal(SelectionMode.Multiple, view.CollectionView.SelectionMode);

        await view.OnSelectionChangedAsync([vm.Items[0], vm.Items[2]]);

        Assert.Equal([vm.Items[0], vm.Items[2]], vm.SelectedItems);
        Assert.IsType<CustomerListViewModel>(f.Top.BindingContext); // no detail opened
    }

    [Fact]
    public void Own_view_model_hides_the_empty_message_while_it_loads()
    {
        var vm = new OwnSupplierListViewModel(null) { IsBusy = true };
        var view = new EntityListView { EmptyView = "No suppliers", BindingContext = vm };

        Assert.Null(view.CollectionView.EmptyView);

        vm.IsBusy = false;

        Assert.Equal("No suppliers", view.CollectionView.EmptyView);
    }

    [Fact]
    public async Task Single_selection_returns_the_tapped_item()
    {
        var f = new Fixture();
        var resultTask = f.Navigator.SelectOneAsync<Customer>();
        var vm = await f.AppearAsync<CustomerListViewModel>();
        var view = new EntityListView { BindingContext = vm, Services = f.Services };

        Assert.Equal(SelectionMode.Single, view.CollectionView.SelectionMode);

        await view.OnSelectionChangedAsync([vm.Items[2]]);

        Assert.Same(vm.Items[2], (await resultTask).Value);
        Assert.Single(f.Stack);
    }

    [Fact]
    public async Task Search_bar_searches_and_clearing_it_resets_the_search()
    {
        var f = new Fixture();
        var vm = await f.OpenListAsync();
        var view = new EntityListView { BindingContext = vm, Services = f.Services };

        view.SearchBar.Text = "an";
        view.SearchBar.OnSearchButtonPressed();
        await WaitForAsync(() => f.Store.Queries[^1].SearchText == "an");
        Assert.Equal(["Anna", "Frank"], vm.Items.Select(c => c.Name));

        view.SearchBar.Text = string.Empty;
        await WaitForAsync(() => f.Store.Queries[^1].SearchText is null);
        Assert.Equal(3, vm.Items.Count);
    }

    [Fact]
    public async Task Count_and_empty_view_follow_the_view_model()
    {
        var f = new Fixture();
        var vm = await f.OpenListAsync();
        var view = new EntityListView { BindingContext = vm, EmptyView = "Nothing here", CountFormat = "{0} customers" };

        Assert.Equal("7 customers", view.CountLabel.Text);
        Assert.Equal("Nothing here", view.CollectionView.EmptyView);
    }

    [Fact]
    public async Task EntityListPage_binds_the_title_and_template()
    {
        var f = new Fixture();
        var vm = await f.OpenListAsync(new ListRequest { PageTitle = "Customers" });
        var template = new DataTemplate(() => new Label());
        var page = new EntityListPage { ItemTemplate = template, BindingContext = vm };

        Assert.Equal("Customers", page.Title);
        Assert.Same(template, page.ListView.CollectionView.ItemTemplate);
    }

    private static async Task WaitForAsync(Func<bool> condition)
    {
        for (var i = 0; i < 100 && !condition(); i++)
        {
            await Task.Delay(10);
        }

        Assert.True(condition());
    }
}
