namespace Honu.Maui.Sample;

public partial class RatingDialog : ContentView
{
    public RatingDialog(RatingViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
