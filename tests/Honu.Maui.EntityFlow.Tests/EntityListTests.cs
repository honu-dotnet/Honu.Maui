using Honu.Maui.EntityFlow;
using Honu.Maui.Navigation;
using Honu.Maui.Toolbar;

namespace Honu.Maui.Tests;

public class EntityListTests
{
    [Fact]
    public async Task List_loads_pages_until_the_store_has_no_more()
    {
        var f = new Fixture();
        var list = await f.OpenListAsync();

        Assert.Equal(["Alice", "Anna", "Bob"], list.Items.Select(i => i.Name));
        Assert.Equal(1, list.ItemThreshold);
        Assert.Equal(7, list.ItemTotalCount);

        await list.ItemThresholdReached.ExecuteAsync(null);
        await list.ItemThresholdReached.ExecuteAsync(null);

        Assert.Equal(7, list.Items.Count);
        Assert.Equal(-1, list.ItemThreshold);

        await list.ItemThresholdReached.ExecuteAsync(null);
        Assert.Equal(3, f.Store.Queries.Count);
    }

    [Fact]
    public async Task List_reports_an_offline_page_until_the_next_reload()
    {
        var f = new Fixture();
        f.Store.Offline = true;
        var list = await f.OpenListAsync();
        Assert.True(list.IsOfflineCopy);

        f.Store.Offline = false;
        await list.ReloadListViewCommandHandler();
        Assert.False(list.IsOfflineCopy);
        Assert.Equal(["Alice", "Anna", "Bob"], list.Items.Select(i => i.Name));
    }

    [Fact]
    public async Task Leaving_a_detail_while_it_loads_reports_no_error()
    {
        var f = new Fixture(withErrorHandler: true);
        var list = await f.OpenListAsync();
        f.Store.HangOnBeginEdit = true;

        await list.SelectionChanged.ExecuteAsync(list.Items[0]);
        var detail = Assert.IsType<CustomerDetailViewModel>(f.Top.BindingContext);
        var appearing = ((IPageLifecycleAware)detail).OnAppearingAsync();
        await detail.OnDestroyedAsync();
        await appearing;

        Assert.Empty(f.Errors.Errors);
    }

    [Fact]
    public async Task Failed_reload_does_not_keep_the_previous_total_count()
    {
        var f = new Fixture(withErrorHandler: true);
        var list = await f.OpenListAsync();
        Assert.NotNull(list.ItemTotalCount);

        f.Store.FailWith = new HttpRequestException("Connection refused.");
        await list.ReloadListViewCommandHandler();

        Assert.Empty(list.Items);
        Assert.Null(list.ItemTotalCount);
    }

    [Fact]
    public async Task Reload_drops_the_results_of_a_load_still_in_flight()
    {
        var f = new Fixture();
        var list = await f.OpenListAsync();
        f.Store.Gate = new TaskCompletionSource();

        var stale = list.HandleItemThresholdReached();
        var reload = list.ReloadListViewCommandHandler();
        f.Store.Gate.SetResult();
        await Task.WhenAll(stale, reload);

        Assert.Equal(["Alice", "Anna", "Bob"], list.Items.Select(i => i.Name));
        Assert.Equal(1, list.ItemThreshold);
        Assert.False(list.IsBusy);
    }

    [Fact]
    public async Task Search_and_sort_reload_the_list()
    {
        var f = new Fixture();
        var list = await f.OpenListAsync();

        await list.SearchCommand.ExecuteAsync("an");
        Assert.Equal(["Anna", "Frank"], list.Items.Select(i => i.Name));

        f.Dialogs.Choice = "By name descending";
        await Fixture.ExecuteAsync(list.SortCommand);
        Assert.Equal("name_desc", list.SelectedSortOption?.Key);
        Assert.Equal(["Frank", "Anna"], list.Items.Select(i => i.Name));
    }

    [Fact]
    public async Task Cancelled_sort_keeps_the_default_option()
    {
        var f = new Fixture();
        var list = await f.OpenListAsync();
        var queries = f.Store.Queries.Count;

        f.Dialogs.Choice = null;
        await Fixture.ExecuteAsync(list.SortCommand);

        Assert.Equal("name", list.SelectedSortOption?.Key);
        Assert.Equal(queries, f.Store.Queries.Count);
    }

    [Fact]
    public async Task List_view_id_and_title_follow_the_request()
    {
        var f = new Fixture();
        var list = await f.OpenListAsync(new ListRequest { PreFilterCode = "vip" });

        Assert.Equal("Customer_vip", list.ListViewId);
        Assert.Equal("Customer", list.PageTitle);
        Assert.Equal("vip", f.Store.Queries[0].PreFilterCode);
    }

    [Fact]
    public async Task Load_error_goes_to_the_error_handler()
    {
        var f = new Fixture(withErrorHandler: true);
        f.Store.FailWith = new InvalidOperationException("db down");

        var list = await f.OpenListAsync();

        Assert.Empty(list.Items);
        Assert.Equal("db down", Assert.Single(f.Errors.Errors).Message);
    }

    [Fact]
    public async Task Load_error_without_handler_propagates()
    {
        var f = new Fixture();
        f.Store.FailWith = new InvalidOperationException("db down");
        await f.Navigator.OpenListAsync<Customer>();

        await Assert.ThrowsAsync<InvalidOperationException>(() => f.AppearAsync<CustomerListViewModel>());
    }

    [Fact]
    public async Task List_toolbar_has_filter_sort_and_confirm()
    {
        var f = new Fixture();
        await f.OpenListAsync();

        var ids = f.Top.GetToolbarDefinitions().Select(d => d.Identifier).ToList();
        Assert.Contains("Honu.EntityFlow.Filter", ids);
        Assert.Contains("Honu.EntityFlow.Sort", ids);
        Assert.Contains("Honu.EntityFlow.Confirm", ids);
        Assert.DoesNotContain("Honu.EntityFlow.Add", ids);
    }
}
