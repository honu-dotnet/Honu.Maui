using Honu.Maui.Navigation;
using Microsoft.Extensions.DependencyInjection;

namespace Honu.Maui.Sample;

/// <summary>
/// Creates an order in steps, see <see cref="OrderWizardViewModel"/>.
/// </summary>
public sealed class OrderWizardUseCase(INavigationService navigation, IServiceProvider services) : IUseCase
{
    public UseCaseGroup Group => UseCaseGroup.Wizard;

    public string Title => "Order wizard";

    public string Description => "Validated steps, a skipped step, a question before Next";

    public async Task<string?> RunAsync()
    {
        var viewModel = ActivatorUtilities.CreateInstance<OrderWizardViewModel>(services);
        await navigation.PushAsync(new OrderWizardPage(viewModel)).ConfigureAwait(true);
        return null;
    }
}
