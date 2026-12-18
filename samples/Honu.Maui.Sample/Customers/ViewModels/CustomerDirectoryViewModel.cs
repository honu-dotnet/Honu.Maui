using CommunityToolkit.Mvvm.Input;
using Honu.Maui.EntityFlow;
using Microsoft.Extensions.DependencyInjection;

namespace Honu.Maui.Sample;

/// <summary>
/// A second list of customers with its own store (sorting) and page size. The row actions change
/// <c>Items</c> in place, so the list keeps its scroll position instead of reloading.
/// </summary>
public sealed class CustomerDirectoryViewModel : EntityListViewModel<Customer>
{
    private readonly CustomerService _customers;

    public CustomerDirectoryViewModel(
        [FromKeyedServices(CustomerStore.Directory)] IEntityStore<Customer> store,
        EntityFlowContext context,
        CustomerService customers)
        : base(store, context, new ListRequest { ListViewId = "CustomerDirectory", HasFilterActionEnabled = false })
    {
        _customers = customers;
        ToggleActiveCommand = new AsyncRelayCommand<Customer>(ToggleActiveAsync);
        DeleteCommand = new AsyncRelayCommand<Customer>(DeleteAsync);
    }

    public override int PageSize => 30;

    public IAsyncRelayCommand<Customer> ToggleActiveCommand { get; }

    public IAsyncRelayCommand<Customer> DeleteCommand { get; }

    protected override string GetPageTitle() => "Directory";

    /// <summary>
    /// Replaces the row with its new state.
    /// </summary>
    private async Task ToggleActiveAsync(Customer? customer)
    {
        if (customer is null)
        {
            return;
        }

        var updated = await _customers.ToggleActiveAsync(customer).ConfigureAwait(true);
        var index = Items.IndexOf(customer);

        if (index >= 0)
        {
            Items[index] = updated;
        }
    }

    /// <summary>
    /// Removes the row after a confirmation.
    /// </summary>
    private async Task DeleteAsync(Customer? customer)
    {
        if (customer is not null
            && await Context.Dialogs.ConfirmAsync("Delete customer?", customer.Name, "Delete", "Cancel").ConfigureAwait(true))
        {
            await _customers.DeleteAsync(customer).ConfigureAwait(true);
            Items.Remove(customer);
            ItemTotalCount--;
        }
    }
}
