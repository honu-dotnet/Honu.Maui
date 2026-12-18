using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public class CreatePageTests
{
    private static Fixture CreateFixture()
        => new(
            extraServices: s => s
                .AddTransient<IEntityStore<Supplier>>(_ => new SupplierStore(new SortOption("name", "Name")))
                .AddSingleton<Greeter>(),
            configure: o => o.AddProvider<InjectingSupplierWorkflowProvider>());

    [Fact]
    public void CreatePage_injects_services_and_passes_runtime_arguments()
    {
        var f = CreateFixture();
        var provider = f.Services.GetRequiredService<InjectingSupplierWorkflowProvider>();
        var request = new ListRequest { IsSelectMode = true, PageTitle = "Pick" };

        var page = Assert.IsType<GreetingSupplierListPage>(provider.CreateListPage(request));
        var vm = Assert.IsType<GreetingSupplierListViewModel>(page.BindingContext);

        Assert.True(vm.IsSelectMode);
        Assert.Equal("Pick", vm.PageTitle);
        Assert.Same(f.Services.GetRequiredService<Greeter>(), vm.Greeter);
        Assert.Equal("Hello list", page.Title);

        // The store is transient: each page gets its own.
        var other = (GreetingSupplierListViewModel)provider.CreateListPage(new ListRequest()).BindingContext;
        Assert.NotSame(vm.UsedStore, other.UsedStore);
    }

    [Fact]
    public void Two_lists_of_one_entity_use_their_own_stores()
    {
        var f = new Fixture(
            extraServices: s => s
                .AddTransient<IEntityStore<Supplier>>(_ => new SupplierStore(new SortOption("name", "Name")))
                .AddKeyedTransient<IEntityStore<Supplier>>("picker", (_, _) => new SupplierStore(new SortOption("city", "City")))
                .AddSingleton<Greeter>(),
            configure: o => o.AddProvider<TwoListSupplierWorkflowProvider>());
        var provider = f.Services.GetRequiredService<TwoListSupplierWorkflowProvider>();

        var list = (GreetingSupplierListViewModel)provider.CreateListPage(new ListRequest()).BindingContext;
        var picker = (SupplierPickerViewModel)provider.CreateListPage(new ListRequest { IsSelectMode = true }).BindingContext;

        Assert.Equal("name", Assert.Single(list.SortOptions).Key);
        Assert.Equal("city", Assert.Single(picker.SortOptions).Key);
        Assert.True(EntityFlowContract.Verify(f.Services).IsValid);
    }

    [Fact]
    public void Pages_built_with_CreatePage_satisfy_the_contract()
    {
        var f = CreateFixture();

        var report = EntityFlowContract.Verify(f.Services, o => o.RequireProviderFor<Supplier>());

        Assert.True(report.IsValid, report.ToString());
        Assert.DoesNotContain(report.Skipped, s => s.StartsWith("Supplier:", StringComparison.Ordinal));
    }

    [Fact]
    public void CreatePage_without_service_provider_explains_the_fix()
    {
        var ex = Assert.Throws<InvalidOperationException>(() => new ProviderWithoutServices().CreateListPage(new ListRequest()));

        Assert.Contains("constructed without an IServiceProvider", ex.Message, StringComparison.Ordinal);
    }
}
