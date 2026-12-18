namespace Honu.Maui.Sample;

public partial class StepPage : ContentPage
{
    public StepPage(StepViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
