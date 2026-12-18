namespace Honu.Maui.Sample;

public partial class LifecyclePage : ContentPage
{
    public LifecyclePage(LifecycleViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
