namespace Honu.Maui.Sample;

public partial class OrderWizardPage : ContentPage
{
    public OrderWizardPage(OrderWizardViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
