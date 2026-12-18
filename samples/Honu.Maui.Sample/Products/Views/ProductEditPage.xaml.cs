namespace Honu.Maui.Sample;

public partial class ProductEditPage : ContentPage
{
    public ProductEditPage(ProductEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
