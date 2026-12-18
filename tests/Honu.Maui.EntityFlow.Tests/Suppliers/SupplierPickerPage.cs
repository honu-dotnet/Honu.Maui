namespace Honu.Maui.Tests;

public sealed class SupplierPickerPage : ContentPage
{
    public SupplierPickerPage(SupplierPickerViewModel viewModel) => BindingContext = viewModel;
}
