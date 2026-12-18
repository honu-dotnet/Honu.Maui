using Honu.Maui.Navigation;

namespace Honu.Maui.Sample;

/// <summary>
/// Navigates to a Shell route with a parameter. The page Shell creates goes through the interceptors
/// like a pushed one.
/// </summary>
public sealed class RouteUseCase(IShellNavigationService navigation) : IUseCase
{
    public const string Route = "greeting";

    public UseCaseGroup Group => UseCaseGroup.Navigation;

    public string Title => "Shell route";

    public string Description => "Opens a registered route with a parameter";

    public async Task<string?> RunAsync()
    {
        var parameters = new Dictionary<string, object> { [nameof(RoutePage.Greeting)] = "Hello from the menu" };
        await navigation.GoToAsync(Route, parameters).ConfigureAwait(true);
        return null;
    }
}
