using Honu.Maui.EntityFlow.Controls;

namespace Honu.Maui.Sample;

public partial class OrderListPage : EntityListPage
{
    public OrderListPage(OrderListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
