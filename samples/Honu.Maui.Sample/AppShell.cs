using Honu.Maui.EntityFlow;
using Honu.Maui.Navigation;

namespace Honu.Maui.Sample;

/// <summary>
/// Three tabs: the menu of use cases and two EntityFlow lists. Root pages are not pushed, so they go
/// through the navigation pipeline here; everything else is pushed onto the stack of the current tab.
/// </summary>
public sealed class AppShell : Microsoft.Maui.Controls.Shell
{
    public AppShell(INavigationService navigation, IEntityFlowNavigator navigator, UseCasesPage useCases)
    {
        _ = navigation.PrepareRootPageAsync(useCases);

        Items.Add(new TabBar
        {
            Items =
            {
                new ShellContent { Title = "Use cases", Route = "use-cases", Content = useCases },
                new ShellContent { Title = "Customers", Route = "customers", Content = navigator.CreateRootListPage<Customer>() },
                new ShellContent { Title = "Orders", Route = "orders", Content = navigator.CreateRootListPage<Order>() },
            },
        });

        Routing.RegisterRoute(RouteUseCase.Route, typeof(RoutePage));
    }
}
