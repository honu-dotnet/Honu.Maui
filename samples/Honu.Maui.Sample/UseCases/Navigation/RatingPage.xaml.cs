namespace Honu.Maui.Sample;

public partial class RatingPage : ContentPage
{
    public RatingPage(RatingViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
