using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Honu.Maui.EntityFlow;
using Honu.Maui.Popups;
using Honu.Maui.Wizard;

namespace Honu.Maui.Sample;

/// <summary>
/// Creates an order in four steps: customer, delivery, address (skipped for a collected order) and summary.
/// </summary>
public sealed class OrderWizardViewModel : ObservableObject
{
    public const string CustomerStep = "customer";
    public const string AddressStep = "address";

    private readonly IEntityStore<Order> _orders;
    private readonly EntityFlowContext _context;
    private readonly IWaitForm _waitForm;
    private Customer? _customer;
    private bool _isDelivered;
    private string _address = string.Empty;
    private string? _problem;

    public OrderWizardViewModel(IEntityStore<Order> orders, EntityFlowContext context, IWaitForm waitForm)
    {
        _orders = orders;
        _context = context;
        _waitForm = waitForm;
        PickCustomerCommand = new AsyncRelayCommand(PickCustomerAsync);
        NavigatingCommand = new AsyncRelayCommand<WizardNavigatingEventArgs>(OnNavigatingAsync);
        FinishCommand = new AsyncRelayCommand(FinishAsync);
    }

    public Customer? Customer
    {
        get => _customer;
        set => SetAndUpdateSummary(ref _customer, value, nameof(Customer));
    }

    public bool IsDelivered
    {
        get => _isDelivered;
        set
        {
            SetAndUpdateSummary(ref _isDelivered, value, nameof(IsDelivered));
            OnPropertyChanged(nameof(IsCollected));
        }
    }

    /// <summary>
    /// Skips the address step.
    /// </summary>
    public bool IsCollected => !IsDelivered;

    public string Address
    {
        get => _address;
        set => SetAndUpdateSummary(ref _address, value, nameof(Address));
    }

    /// <summary>
    /// Why the wizard did not go on.
    /// </summary>
    public string? Problem { get => _problem; private set => SetProperty(ref _problem, value); }

    public string Summary => $"{Customer?.Name}: {(IsDelivered ? $"deliver to {Address}" : "collected by the customer")}";

    public ICommand PickCustomerCommand { get; }

    public ICommand NavigatingCommand { get; }

    public IAsyncRelayCommand FinishCommand { get; }

    private void SetAndUpdateSummary<T>(ref T field, T value, string propertyName)
    {
        if (SetProperty(ref field, value, propertyName))
        {
            OnPropertyChanged(nameof(Summary));
        }
    }

    private async Task PickCustomerAsync()
    {
        var result = await _context.Navigator.SelectOneAsync<Customer>().ConfigureAwait(true);

        if (result.IsConfirmed)
        {
            Customer = result.Value;
        }
    }

    /// <summary>
    /// Checks a step before the wizard leaves it. Going back is always allowed.
    /// </summary>
    private async Task OnNavigatingAsync(WizardNavigatingEventArgs? args)
    {
        Problem = null;

        if (args is not { Direction: WizardNavigationDirection.Next })
        {
            return;
        }

        switch (args.NavigatingFrom?.StepId)
        {
            case CustomerStep when Customer is null:
                Cancel(args, "Pick a customer.");
                break;

            case CustomerStep when !Customer.IsActive:
                // The deferral makes the wizard wait for the answer.
                using (args.GetDeferral())
                {
                    args.Cancel = !await _context.Dialogs
                        .ConfirmAsync("Inactive customer", "Create the order anyway?", "Yes", "No")
                        .ConfigureAwait(true);
                }

                break;

            case AddressStep when string.IsNullOrWhiteSpace(Address):
                Cancel(args, "Enter the address.");
                break;
        }
    }

    private void Cancel(WizardNavigatingEventArgs args, string problem)
    {
        args.Cancel = true;
        Problem = problem;
    }

    /// <summary>
    /// Saves the order through its store under the wait form, closes the wizard and opens the order.
    /// </summary>
    private async Task FinishAsync()
    {
        await using var session = await _orders.BeginEditAsync(new EditContext<Order>(null, isNew: true)).ConfigureAwait(true);
        var order = session.Entity;
        order.Number = $"W-{DateTime.Now:HHmmss}";
        order.SetCustomer(Customer!);
        order.DeliveryAddress = IsDelivered ? Address : string.Empty;
        await _waitForm.RunAsync("Saving…", () => session.SaveAsync()).ConfigureAwait(true);

        await _context.Navigation.PopAsync().ConfigureAwait(true);
        await _context.Navigator.OpenDetailAsync(session.Entity).ConfigureAwait(true);
    }
}
