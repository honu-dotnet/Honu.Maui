using Honu.Maui.EntityFlow.Controls;

namespace Honu.Maui.Sample;

public partial class ProductListPage : EntityListPage
{
    public ProductListPage(ProductListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
