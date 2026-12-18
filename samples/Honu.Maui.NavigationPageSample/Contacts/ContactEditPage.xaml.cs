namespace Honu.Maui.NavigationPageSample;

public partial class ContactEditPage : ContentPage
{
    public ContactEditPage(ContactEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
