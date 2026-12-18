using System.ComponentModel.DataAnnotations;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

public sealed class OrderEditViewModel : EntityEditViewModel<Order>
{
    public OrderEditViewModel(IEntityStore<Order> store, EntityFlowContext context, EditContext<Order> editContext)
        : base(store, context, editContext)
    {
        SelectCustomerCommand = new AsyncRelayCommand(SelectCustomerAsync);
    }

    public string Title => EditContext.IsNew ? "New order" : "Edit order";

    public ICommand SelectCustomerCommand { get; }

    public override (bool IsEditable, string Reason) GetModelEditableState()
        => EditContext.Model is { } order && OrderRules.IsClosed(order)
            ? (false, "The order is closed.")
            : (true, string.Empty);

    public override void ValidateModel()
    {
        if (string.IsNullOrWhiteSpace(ModelInstance?.Number))
        {
            throw new ValidationException("Number is required.");
        }

        if (ModelInstance.CustomerId is null)
        {
            throw new ValidationException("Select a customer.");
        }
    }

    /// <summary>
    /// Prefills a new order from the template passed to <c>CreateAsync</c>. Changes made here do not count
    /// as unsaved changes.
    /// </summary>
    protected override async Task OnInitializeAsync(CancellationToken cancellationToken)
    {
        await base.OnInitializeAsync(cancellationToken).ConfigureAwait(true);

        if (EditContext is { IsNew: true, Model: { } template } && ModelInstance is not null)
        {
            ModelInstance.CustomerId = template.CustomerId;
            ModelInstance.CustomerName = template.CustomerName;
        }
    }

    /// <summary>
    /// Opens the customer list in select mode and waits for the choice.
    /// </summary>
    private async Task SelectCustomerAsync()
    {
        var result = await Navigator.SelectOneAsync<Customer>().ConfigureAwait(true);

        if (result.IsConfirmed && result.Value is { } customer)
        {
            ModelInstance?.SetCustomer(customer);
        }
    }
}
