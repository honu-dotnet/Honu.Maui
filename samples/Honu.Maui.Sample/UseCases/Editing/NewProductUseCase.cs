using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// The save pipeline in <see cref="ProductEditViewModel"/> and the after-save page of <see cref="ProductWorkflowProvider"/>.
/// </summary>
public sealed class NewProductUseCase(IEntityFlowNavigator navigator) : IUseCase
{
    public UseCaseGroup Group => UseCaseGroup.Editing;

    public string Title => "New product";

    public string Description => "Values completed before save, custom page after save";

    public async Task<string?> RunAsync()
    {
        await navigator.CreateAsync<Product>().ConfigureAwait(true);
        return null;
    }
}
