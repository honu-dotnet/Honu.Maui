namespace Honu.Maui.Sample;

public partial class CustomerFilterPage : ContentPage
{
    public CustomerFilterPage(CustomerFilterViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
