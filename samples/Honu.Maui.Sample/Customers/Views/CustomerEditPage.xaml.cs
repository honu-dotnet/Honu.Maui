namespace Honu.Maui.Sample;

public partial class CustomerEditPage : ContentPage
{
    public CustomerEditPage(CustomerEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
