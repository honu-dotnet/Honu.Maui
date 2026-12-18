using Honu.Maui.EntityFlow.Controls;

namespace Honu.Maui.Sample;

public partial class CustomerListPage : EntityListPage
{
    public CustomerListPage(CustomerListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
