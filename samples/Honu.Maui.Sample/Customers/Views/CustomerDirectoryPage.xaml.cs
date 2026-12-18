namespace Honu.Maui.Sample;

public partial class CustomerDirectoryPage : ContentPage
{
    public CustomerDirectoryPage(CustomerDirectoryViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
