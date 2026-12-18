using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// Order detail. Also loads the order's customer, so the page can link to its detail.
/// </summary>
public sealed class OrderDetailViewModel(IEntityStore<Order> store, EntityFlowContext context, Order entity, IEntityStore<Customer> customers)
    : EntityDetailViewModel<Order>(store, context, entity)
{
    private Customer? _customer;

    public bool IsClosed => OrderRules.IsClosed(ModelInstance);

    /// <summary>
    /// The order's customer, once loaded; null when it was deleted.
    /// </summary>
    public Customer? Customer
    {
        get => _customer;
        private set => SetProperty(ref _customer, value);
    }

    protected override async Task OnInitializeAsync(CancellationToken cancellationToken)
    {
        await base.OnInitializeAsync(cancellationToken).ConfigureAwait(true);
        Customer = ModelInstance.CustomerId is { } id
            ? await customers.ReloadAsync(new Customer { Id = id }, cancellationToken).ConfigureAwait(true)
            : null;
    }

    protected override void OnInitializeFinished() => IsEditable = !IsClosed;
}
