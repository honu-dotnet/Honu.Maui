using Honu.Maui.Navigation;
using Honu.Maui.Toolbar;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// Registers the workflow toolbar items on pages whose binding context is an EntityFlow view model:
/// Filter and Sort (and optionally Add) on lists, Confirm when several items are selected, Edit on details, Save on edits.
/// </summary>
internal sealed class EntityFlowToolbarInterceptor : IPageNavigationInterceptor
{
    public EntityFlowToolbarInterceptor(EntityFlowOptions options)
    {
        Options = options;
    }

    public EntityFlowOptions Options { get; }

    public int Order => 0;

    public ValueTask OnBeforePushAsync(Page page, NavigationContext context)
    {
        switch (page.BindingContext)
        {
            case IEntityListViewModel:
                RegisterList(page);
                break;
            case IEntityDetailViewModel:
                RegisterDetail(page);
                break;
            case IEntityEditViewModel:
                RegisterEdit(page);
                break;
        }

        return ValueTask.CompletedTask;
    }

    private void RegisterList(Page page)
    {
        Item(page, Options.Filter, 2000000001)
            .UseIconEvaluator<IEntityListViewModel>(vm => vm.HasFilter ? Options.Filter.ActiveIcon ?? Options.Filter.Icon : Options.Filter.Icon)
            .UseVisibilityEvaluator<IEntityListViewModel>(vm => vm.IsFilterEnabled && !vm.IsSelectMode)
            .UseCommand<IEntityListViewModel>(vm => Execute(vm.FilterCommand))
            .Register();

        Item(page, Options.Sort, 2000000000)
            .UseVisibilityEvaluator<IEntityListViewModel>(vm => vm.IsSortEnabled)
            .UseCommand<IEntityListViewModel>(vm => Execute(vm.SortCommand))
            .Register();

        if (Options.AddToolbarItemEnabled)
        {
            Item(page, Options.Add, 1999999999)
                .UseVisibilityEvaluator<IEntityListViewModel>(vm => vm.IsAddButtonVisible && !vm.IsSelectMode)
                .UseCommand<IEntityListViewModel>(vm => Execute(vm.AddCommand))
                .Register();
        }

        Item(page, Options.Confirm, 2100000000)
            .UseVisibilityEvaluator<IEntityListViewModel>(vm => vm.IsSelectMode && vm.AllowMultipleSelection)
            .UseCommand<IEntityListViewModel>(vm => Execute(vm.ConfirmSelectionCommand))
            .Register();
    }

    private void RegisterDetail(Page page)
        => Item(page, Options.Edit, 2000000000)
            .UseVisibilityEvaluator<IEntityDetailViewModel>(vm => vm.IsEditable)
            .UseCommand<IEntityDetailViewModel>(vm => Execute(vm.EditCommand))
            .Register();

    private void RegisterEdit(Page page)
        => Item(page, Options.Save, 2000000000)
            .UseVisibilityEvaluator<IEntityEditViewModel>(vm => vm.IsEditable)
            .UseCommand<IEntityEditViewModel>(vm => vm.SaveCommand.ExecuteAsync(null))
            .Register();

    private static ToolbarItemBuilder Item(Page page, EntityFlowToolbarItemOptions options, int priority)
        => page.CreateToolbarItem(options.AutomationId)
            .UseText(options.Text)
            .UseIcon(options.Icon)
            .UseAutomationId(options.AutomationId)
            .UseOrder(ToolbarItemOrder.Primary)
            .UsePriority(priority);

    private static Task Execute(System.Windows.Input.ICommand command)
    {
        if (command is CommunityToolkit.Mvvm.Input.IAsyncRelayCommand asyncCommand)
        {
            return asyncCommand.ExecuteAsync(null);
        }

        if (command.CanExecute(null))
        {
            command.Execute(null);
        }

        return Task.CompletedTask;
    }
}
