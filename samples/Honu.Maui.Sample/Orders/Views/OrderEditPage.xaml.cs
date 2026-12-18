namespace Honu.Maui.Sample;

public partial class OrderEditPage : ContentPage
{
    public OrderEditPage(OrderEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
