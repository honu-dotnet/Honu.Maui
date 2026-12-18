using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public class RefreshOnReappearingTests
{
    [Fact]
    public async Task List_reloads_when_it_appears_again()
    {
        var f = new Fixture();
        var vm = await f.OpenListAsync();
        var queries = f.Store.Queries.Count;

        await vm.OnDisappearingAsync();
        f.Store.Rows[0].Name = "Aaron";
        await vm.OnAppearingAsync();

        Assert.Equal(queries + 1, f.Store.Queries.Count);
        Assert.Equal("Aaron", vm.Items[0].Name);
    }

    [Fact]
    public async Task List_reloaded_while_hidden_does_not_reload_again()
    {
        var f = new Fixture();
        var vm = await f.OpenListAsync();

        await vm.OnDisappearingAsync();
        await vm.ReloadListViewCommandHandler(); // e.g. a filter applied on the filter page
        var queries = f.Store.Queries.Count;
        await vm.OnAppearingAsync();

        Assert.Equal(queries, f.Store.Queries.Count);
    }

    [Fact]
    public async Task List_without_RefreshOnReappearing_keeps_its_items()
    {
        var f = new Fixture();
        var vm = await f.OpenListAsync(new ListRequest { RefreshOnReappearing = false });
        var queries = f.Store.Queries.Count;

        await vm.OnDisappearingAsync();
        await vm.OnAppearingAsync();

        Assert.Equal(queries, f.Store.Queries.Count);
    }
}
