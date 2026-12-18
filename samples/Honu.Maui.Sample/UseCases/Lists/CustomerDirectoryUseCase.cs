using Honu.Maui.Navigation;
using Microsoft.Extensions.DependencyInjection;

namespace Honu.Maui.Sample;

/// <summary>
/// A list page outside the provider: created by the app and pushed like any other page.
/// </summary>
public sealed class CustomerDirectoryUseCase(INavigationService navigation, IServiceProvider services) : IUseCase
{
    public UseCaseGroup Group => UseCaseGroup.Lists;

    public string Title => "Customer directory";

    public string Description => "A second list with its own page, sorting and row actions";

    public async Task<string?> RunAsync()
    {
        var viewModel = ActivatorUtilities.CreateInstance<CustomerDirectoryViewModel>(services);
        await navigation.PushAsync(new CustomerDirectoryPage(viewModel)).ConfigureAwait(true);
        return null;
    }
}
