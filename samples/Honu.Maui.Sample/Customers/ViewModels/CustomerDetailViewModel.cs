using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// Customer detail. Edit comes from EntityFlow; the other actions are the app's own and
/// <see cref="CustomerDetailPage"/> puts them into the toolbar.
/// </summary>
public sealed class CustomerDetailViewModel : EntityDetailViewModel<Customer>
{
    private readonly CustomerService _customers;

    public CustomerDetailViewModel(IEntityStore<Customer> store, EntityFlowContext context, Customer entity, CustomerService customers)
        : base(store, context, entity)
    {
        _customers = customers;
        ShowOrdersCommand = new AsyncRelayCommand(() => Navigator.OpenListAsync<Order>(CustomerOrders.Request(ModelInstance)));
    }

    public ICommand ShowOrdersCommand { get; }

    /// <summary>
    /// Caption of the toolbar action, bound with <c>UseBinding</c>.
    /// </summary>
    public string ToggleActiveText => ModelInstance.IsActive ? "Deactivate" : "Activate";

    public async Task ToggleActiveAsync()
    {
        UpdateModelInstance(await _customers.ToggleActiveAsync(ModelInstance).ConfigureAwait(true));
        OnPropertyChanged(nameof(ToggleActiveText));
    }

    public Task CreateOrderAsync() => Navigator.CreateAsync(CustomerOrders.NewOrder(ModelInstance));

    /// <summary>
    /// Deletes the customer after a confirmation and goes back; the list reloads when it appears again.
    /// </summary>
    public async Task DeleteAsync()
    {
        if (await Context.Dialogs.ConfirmAsync("Delete customer?", ModelInstance.Name, "Delete", "Cancel").ConfigureAwait(true))
        {
            await _customers.DeleteAsync(ModelInstance).ConfigureAwait(true);
            await Context.Navigation.PopAsync().ConfigureAwait(true);
        }
    }
}
