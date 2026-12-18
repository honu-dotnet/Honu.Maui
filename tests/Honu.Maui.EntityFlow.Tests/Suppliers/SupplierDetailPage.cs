namespace Honu.Maui.Tests;

public sealed class SupplierDetailPage : ContentPage
{
    public SupplierDetailPage(SupplierDetailViewModel viewModel) => BindingContext = viewModel;
}
