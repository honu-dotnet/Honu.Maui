namespace Honu.Maui.Sample;

public partial class ProductLabelPage : ContentPage
{
    public ProductLabelPage(ProductLabelViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
