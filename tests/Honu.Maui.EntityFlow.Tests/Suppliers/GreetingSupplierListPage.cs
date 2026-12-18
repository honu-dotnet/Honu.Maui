namespace Honu.Maui.Tests;

public sealed class GreetingSupplierListPage : ContentPage
{
    public GreetingSupplierListPage(GreetingSupplierListViewModel viewModel, Greeter greeter)
    {
        BindingContext = viewModel;
        Title = greeter.Greet("list");
    }
}
