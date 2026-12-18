using Honu.Maui.EntityFlow;
using Honu.Maui.Toolbar;

namespace Honu.Maui.Tests;

public class EntityWorkflowTests
{
    [Fact]
    public async Task Edit_from_detail_replaces_detail_and_edit_with_a_new_detail()
    {
        var f = new Fixture();
        var list = await f.OpenListAsync();
        var listPage = f.Top;

        await list.SelectionChanged.ExecuteAsync(list.Items[0]);
        var detail = await f.AppearAsync<CustomerDetailViewModel>();
        Assert.Equal("Alice", detail.ModelInstance.Name);
        Assert.Contains("Honu.EntityFlow.Edit", f.Top.GetToolbarDefinitions().Select(d => d.Identifier));

        await Fixture.ExecuteAsync(detail.EditCommand);
        var edit = await f.AppearAsync<CustomerEditViewModel>();
        Assert.Contains("Honu.EntityFlow.Save", f.Top.GetToolbarDefinitions().Select(d => d.Identifier));

        edit.ModelInstance!.Name = "Alicia";
        Assert.True(edit.IsChangedRecord);
        Assert.Contains("Name", edit.ChangedProperties);

        await edit.SaveCommand.ExecuteAsync(null);

        Assert.Equal("Alicia", f.Store.Rows.Single(r => r.Id == 1).Name);
        Assert.Equal(3, f.Stack.Count);
        Assert.Same(listPage, f.Stack[1]);
        var newDetail = Assert.IsType<CustomerDetailViewModel>(f.Top.BindingContext);
        Assert.NotSame(detail, newDetail);
        Assert.Equal("Alicia", newDetail.ModelInstance.Name);
    }

    [Fact]
    public async Task Create_from_list_replaces_the_edit_with_the_detail()
    {
        var f = new Fixture();
        var list = await f.OpenListAsync();

        await Fixture.ExecuteAsync(list.AddCommand);
        var edit = await f.AppearAsync<CustomerEditViewModel>();
        Assert.True(edit.EditContext.IsNew);

        edit.ModelInstance!.Name = "Zoe";
        await edit.SaveCommand.ExecuteAsync(null);

        Assert.Equal(8, f.Store.Rows.Count);
        Assert.Equal(3, f.Stack.Count);
        Assert.Equal("Zoe", Assert.IsType<CustomerDetailViewModel>(f.Top.BindingContext).ModelInstance.Name);
    }

    [Fact]
    public async Task Edit_opened_without_a_detail_removes_only_the_edit()
    {
        var f = new Fixture();
        await f.OpenListAsync();
        var other = new ContentPage();
        await f.Navigation.PushAsync(other);

        await f.Navigator.OpenEditAsync(f.Store.Rows[1].Copy());
        var edit = await f.AppearAsync<CustomerEditViewModel>();
        edit.ModelInstance!.Name = "Robert";
        await edit.SaveCommand.ExecuteAsync(null);

        Assert.Equal(4, f.Stack.Count);
        Assert.Same(other, f.Stack[2]);
        Assert.IsType<CustomerDetailViewModel>(f.Top.BindingContext);
    }

    [Fact]
    public async Task Edit_of_another_entity_keeps_the_detail_it_was_opened_from()
    {
        var f = new Fixture(
            extraServices: s => s.AddTransient<IEntityStore<Supplier>>(_ => new SupplierStore()),
            configure: o => o.AddProvider<SupplierWorkflowProvider>());
        await f.OpenListAsync();
        await f.Navigator.OpenDetailAsync(f.Store.Rows[0].Copy());
        var detail = f.Top;
        var supplier = new Supplier();

        await f.Navigator.OpenEditAsync(supplier);
        await f.Navigator.CompleteEditAsync(new EntitySavedContext<Supplier>(supplier, false, new EditContext<Supplier>(supplier, false)));

        Assert.IsType<SupplierDetailViewModel>(f.Top.BindingContext);
        Assert.Same(detail, f.Stack[^2]);
    }

    [Fact]
    public async Task Go_back_after_save_pops_the_edit()
    {
        var f = new Fixture();
        CustomerWorkflowProvider.AfterSave = AfterSaveAction.GoBack;
        await f.OpenListAsync();
        await f.Navigator.CreateAsync<Customer>();
        var edit = await f.AppearAsync<CustomerEditViewModel>();
        edit.ModelInstance!.Name = "Zoe";

        await edit.SaveCommand.ExecuteAsync(null);

        Assert.Equal(2, f.Stack.Count);
        Assert.IsType<CustomerListViewModel>(f.Top.BindingContext);
    }

    [Fact]
    public async Task Failed_validation_keeps_the_edit_and_reports_the_error()
    {
        var f = new Fixture(withErrorHandler: true);
        await f.OpenListAsync();
        await f.Navigator.CreateAsync<Customer>();
        var edit = await f.AppearAsync<CustomerEditViewModel>();
        edit.FailValidation = true;

        await edit.SaveCommand.ExecuteAsync(null);

        Assert.Same(edit, f.Top.BindingContext);
        Assert.Equal(7, f.Store.Rows.Count);
        Assert.Single(f.Errors.Errors);
    }

    [Fact]
    public async Task Edits_after_a_failure_behind_the_save_are_saved_by_the_next_one()
    {
        var f = new Fixture(withErrorHandler: true);
        f.Store.ReplaceEntityOnSave = true;
        await f.OpenListAsync();
        await f.Navigator.CreateAsync<Customer>();
        var edit = await f.AppearAsync<CustomerEditViewModel>();
        edit.ModelInstance!.Name = "First";
        edit.FailAfterSave = true;
        await edit.SaveCommand.ExecuteAsync(null);
        Assert.Single(f.Errors.Errors);

        edit.FailAfterSave = false;
        edit.ModelInstance!.Name = "Second";
        Assert.True(edit.IsChangedRecord);
        await edit.SaveCommand.ExecuteAsync(null);

        Assert.Equal(8, f.Store.Rows.Count);
        Assert.Contains(f.Store.Rows, r => r.Name == "Second");
        Assert.DoesNotContain(f.Store.Rows, r => r.Name == "First");
    }

    [Fact]
    public async Task Unsaved_changes_ask_before_leaving()
    {
        var f = new Fixture();
        await f.OpenListAsync();
        await f.Navigator.OpenEditAsync(f.Store.Rows[0].Copy());
        var edit = await f.AppearAsync<CustomerEditViewModel>();

        Assert.True(await f.Host.UserBackAsync());
        Assert.Equal(0, f.Dialogs.ConfirmCount);

        await f.Navigator.OpenEditAsync(f.Store.Rows[0].Copy());
        edit = await f.AppearAsync<CustomerEditViewModel>();
        edit.ModelInstance!.Name = "changed";

        f.Dialogs.Confirm = false;
        Assert.False(await f.Host.UserBackAsync());
        Assert.Same(edit, f.Top.BindingContext);
        Assert.Equal(0, edit.BeforeBackCount);

        f.Dialogs.Confirm = true;
        Assert.True(await f.Host.UserBackAsync());
        Assert.Equal(2, f.Dialogs.ConfirmCount);
        Assert.Equal(1, edit.BeforeBackCount);
    }

    [Fact]
    public async Task Detail_is_refused_when_the_provider_says_so()
    {
        var f = new Fixture();
        var refusing = new RefusingWorkflowProvider();
        var registry = new EntityWorkflowRegistry([refusing]);
        var navigator = new EntityFlowNavigator(f.Navigation, registry);

        await Assert.ThrowsAsync<InvalidOperationException>(() => navigator.OpenDetailAsync(new Customer { Id = 1 }));
    }

    [Fact]
    public async Task Select_mode_returns_the_selected_entities()
    {
        var f = new Fixture();
        var resultTask = f.Navigator.SelectAsync<Customer>();
        var list = await f.AppearAsync<CustomerListViewModel>();
        Assert.True(list.IsSelectMode);

        await list.SelectionChanged.ExecuteAsync(list.Items[0]);
        await list.SelectionChanged.ExecuteAsync(list.Items[1]);
        await list.SelectionChanged.ExecuteAsync(list.Items[1]);
        await Fixture.ExecuteAsync(list.ConfirmSelectionCommand);

        var result = await resultTask;
        Assert.True(result.IsConfirmed);
        Assert.Equal("Alice", Assert.Single(result.Value!).Name);
        Assert.Single(f.Stack);
    }

    [Fact]
    public async Task Single_selection_returns_the_tapped_entity_without_confirm()
    {
        var f = new Fixture();
        var resultTask = f.Navigator.SelectOneAsync<Customer>();
        var list = await f.AppearAsync<CustomerListViewModel>();
        Assert.True(list.IsSelectMode);
        Assert.False(list.AllowMultipleSelection);

        await list.SelectionChanged.ExecuteAsync(list.Items[1]);

        var result = await resultTask;
        Assert.True(result.IsConfirmed);
        Assert.Same(list.Items[1], result.Value);
        Assert.Single(f.Stack);
    }

    [Fact]
    public async Task Going_back_cancels_a_single_selection()
    {
        var f = new Fixture();
        var resultTask = f.Navigator.SelectOneAsync<Customer>();
        await f.AppearAsync<CustomerListViewModel>();

        await f.Navigation.PopAsync();

        Assert.False((await resultTask).IsConfirmed);
    }

    [Fact]
    public async Task Filter_is_applied_stored_and_cleared()
    {
        var f = new Fixture();
        var list = await f.OpenListAsync();
        Assert.True(list.IsFilterEnabled);
        Assert.False(list.HasFilter);

        await Fixture.ExecuteAsync(list.FilterCommand);
        var filter = Assert.IsType<CustomerFilterViewModel>(f.Top.BindingContext);
        filter.FilterInstance.NameStartsWith = "a";
        await Fixture.ExecuteAsync(filter.ApplyFilterCommand);

        Assert.Same(list, f.Top.BindingContext);
        Assert.True(list.HasFilter);
        Assert.Equal(["Alice", "Anna"], list.Items.Select(i => i.Name));
        var store = f.Services.GetRequiredService<IListFilterStore>();
        Assert.NotNull(await store.LoadAsync("Customer__" + typeof(CustomerFilter).FullName));

        await Fixture.ExecuteAsync(list.FilterCommand);
        filter = Assert.IsType<CustomerFilterViewModel>(f.Top.BindingContext);
        Assert.Equal("a", filter.FilterInstance.NameStartsWith);
        await Fixture.ExecuteAsync(filter.CancelFilterCommand);

        Assert.False(list.HasFilter);
        Assert.Equal(3, list.Items.Count);
        Assert.Null(await store.LoadAsync("Customer__" + typeof(CustomerFilter).FullName));
    }
}
