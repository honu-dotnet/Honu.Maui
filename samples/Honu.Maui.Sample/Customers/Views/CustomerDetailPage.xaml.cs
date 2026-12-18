using Honu.Maui.Toolbar;

namespace Honu.Maui.Sample;

/// <summary>
/// Customer detail with its own toolbar actions next to the Edit item of EntityFlow.
/// </summary>
public partial class CustomerDetailPage : ContentPage
{
    public CustomerDetailPage(CustomerDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;

        this.CreateToolbarItem("Customer.NewOrder")
            .UseText("New order")
            .UseOrder(ToolbarItemOrder.Secondary)
            .UseVisibilityEvaluator<CustomerDetailViewModel>(vm => vm.ModelInstance.IsActive)
            .UseCommand<CustomerDetailViewModel>(vm => vm.CreateOrderAsync())
            .Register();

        this.CreateToolbarItem("Customer.ToggleActive")
            .UseBinding(MenuItem.TextProperty, () => Binding.Create(static (CustomerDetailViewModel vm) => vm.ToggleActiveText))
            .UseOrder(ToolbarItemOrder.Secondary)
            .UseCommand<CustomerDetailViewModel>(vm => vm.ToggleActiveAsync())
            .Register();

        this.CreateToolbarItem("Customer.Delete")
            .UseText("Delete")
            .UseOrder(ToolbarItemOrder.Secondary)
            .UseCommand<CustomerDetailViewModel>(vm => vm.DeleteAsync())
            .Register();
    }
}
