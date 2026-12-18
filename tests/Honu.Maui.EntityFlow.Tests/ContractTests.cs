using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public class ContractTests
{
    [Fact]
    public void Correct_wiring_passes()
    {
        var f = new Fixture(
            extraServices: s => s.AddTransient<IEntityStore<Supplier>>(_ => new SupplierStore(new SortOption("name", "Name"))),
            configure: o => o.AddProvider<SupplierWorkflowProvider>());

        var report = EntityFlowContract.Verify(f.Services, o => o.RequireProviderFor<Supplier>().RequireProviderFor<Customer>());

        Assert.True(report.IsValid, report.ToString());
        report.ThrowIfInvalid();

        // The fixture's customer provider uses its store directly, not through the container.
        Assert.Contains(report.Skipped, s => s.StartsWith("Customer: no IEntityStore<Customer>", StringComparison.Ordinal));
    }

    [Fact]
    public void Entity_without_provider_is_reported()
    {
        var f = new Fixture();

        var report = EntityFlowContract.Verify(f.Services, o => o.RequireProvidersFor(typeof(Supplier).Assembly));

        Assert.Contains(report.Problems, p => p.StartsWith("Supplier: no workflow provider", StringComparison.Ordinal));
        Assert.DoesNotContain(report.Problems, p => p.StartsWith("Customer:", StringComparison.Ordinal));
    }

    [Fact]
    public void Ignored_entity_is_not_required()
    {
        var f = new Fixture();

        var report = EntityFlowContract.Verify(f.Services, o => o.RequireProvidersFor(typeof(Supplier).Assembly).Ignore<Supplier>());

        Assert.True(report.IsValid, report.ToString());
    }

    [Fact]
    public void Miswired_provider_reports_each_mistake()
    {
        var f = new Fixture(
            extraServices: s => s.AddTransient<IEntityStore<Supplier>>(_ => new SupplierStore()),
            configure: o => o.AddProvider<MiswiredSupplierWorkflowProvider>());

        var report = EntityFlowContract.Verify(f.Services);

        Assert.Contains(report.Problems, p => p.Contains("ignores the ListRequest", StringComparison.Ordinal));
        Assert.Contains(report.Problems, p => p.Contains("edit page for a new entity's BindingContext is SupplierDetailViewModel, expected EntityEditViewModel<Supplier>", StringComparison.Ordinal));
        Assert.Contains(report.Problems, p => p.Contains("creating the detail page failed: InvalidOperationException: StaticResource not found", StringComparison.Ordinal));
        Assert.Contains(report.Problems, p => p.Contains("filter page's BindingContext is null", StringComparison.Ordinal));

        var ex = Assert.Throws<EntityFlowContractException>(report.ThrowIfInvalid);
        Assert.Contains("ignores the ListRequest", ex.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Own_view_models_satisfy_the_contract()
    {
        var f = new Fixture(configure: o => o.AddProvider<OwnViewModelsSupplierWorkflowProvider>());

        var report = EntityFlowContract.Verify(f.Services, o => o.RequireProviderFor<Supplier>());

        Assert.True(report.IsValid, report.ToString());
    }

    [Fact]
    public void View_model_of_another_entity_is_reported()
    {
        var f = new Fixture(configure: o => o.AddProvider<WrongEntitySupplierWorkflowProvider>());

        var report = EntityFlowContract.Verify(f.Services, o => o.RequireProviderFor<Supplier>());

        Assert.Contains(report.Problems, p => p.Contains("Supplier: the list page's BindingContext is CustomerListViewModel, expected EntityListViewModel<Supplier>", StringComparison.Ordinal));
    }

    [Fact]
    public void Shared_store_and_bad_sort_options_are_reported()
    {
        var f = new Fixture(
            extraServices: s => s.AddSingleton<IEntityStore<Supplier>>(new SupplierStore(new SortOption("name", "Name"), new SortOption("name", "Name again"), new SortOption("city", " "))),
            configure: o => o.AddProvider<SupplierWorkflowProvider>());

        var report = EntityFlowContract.Verify(f.Services, o => o.CreatePages = false);

        Assert.Contains(report.Problems, p => p.Contains("is not transient", StringComparison.Ordinal));
        Assert.Contains(report.Problems, p => p.Contains("sort key 'name' is registered 2 times", StringComparison.Ordinal));
        Assert.Contains(report.Problems, p => p.Contains("empty key or display name ('city'", StringComparison.Ordinal));
    }

    [Fact]
    public void Keyed_stores_are_checked()
    {
        var f = new Fixture(
            extraServices: s => s
                .AddTransient<IEntityStore<Supplier>>(_ => new SupplierStore(new SortOption("name", "Name")))
                .AddKeyedTransient<IEntityStore<Supplier>>("picker", (_, _) => new SupplierStore(new SortOption("city", "City"), new SortOption("city", "City again")))
                .AddKeyedSingleton<IEntityStore<Supplier>>("shared", new SupplierStore()),
            configure: o => o.AddProvider<SupplierWorkflowProvider>());

        var report = EntityFlowContract.Verify(f.Services, o => o.CreatePages = false);

        Assert.Equal(2, report.Problems.Count);
        Assert.Contains(report.Problems, p => p.Contains("sort key 'city' is registered 2 times in keyed IEntityStore<Supplier> (1 of 2)", StringComparison.Ordinal));
        Assert.Contains(report.Problems, p => p.Contains("keyed IEntityStore<Supplier> (2 of 2) is not transient", StringComparison.Ordinal));
    }

    [Fact]
    public void Keyed_store_that_cannot_be_created_is_reported()
    {
        var f = new Fixture(
            extraServices: s => s
                .AddTransient<IEntityStore<Supplier>>(_ => new SupplierStore())
                .AddKeyedTransient<IEntityStore<Supplier>>("picker", (_, _) => throw new InvalidOperationException("No client.")),
            configure: o => o.AddProvider<SupplierWorkflowProvider>());

        var report = EntityFlowContract.Verify(f.Services, o => o.CreatePages = false);

        Assert.Contains("keyed IEntityStore<Supplier> cannot be created: InvalidOperationException: No client.", Assert.Single(report.Problems), StringComparison.Ordinal);
    }

    [Fact]
    public void Missing_EntityFlow_registration_is_reported()
    {
        var report = EntityFlowContract.Verify(new ServiceCollection().BuildServiceProvider());

        Assert.Single(report.Problems);
        Assert.StartsWith("EntityFlow is not registered", report.Problems[0], StringComparison.Ordinal);
    }
}
