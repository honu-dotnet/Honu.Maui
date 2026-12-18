namespace Honu.Maui.Sample;

public partial class UseCasesPage : ContentPage
{
    public UseCasesPage(UseCasesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
