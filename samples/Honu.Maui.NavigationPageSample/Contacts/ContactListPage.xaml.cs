using Honu.Maui.EntityFlow.Controls;

namespace Honu.Maui.NavigationPageSample;

public partial class ContactListPage : EntityListPage
{
    public ContactListPage(ContactListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
