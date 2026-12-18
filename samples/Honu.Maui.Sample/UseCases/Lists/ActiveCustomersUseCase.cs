using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// The same list opened differently with a <see cref="ListRequest"/>. Its filter is stored separately, because the list identity includes the prefilter.
/// </summary>
public sealed class ActiveCustomersUseCase(IEntityFlowNavigator navigator) : IUseCase
{
    public UseCaseGroup Group => UseCaseGroup.Lists;

    public string Title => "Active customers";

    public string Description => "The same list with a prefilter, its own title and no Add";

    public async Task<string?> RunAsync()
    {
        await navigator.OpenListAsync<Customer>(new ListRequest
        {
            PageTitle = "Active customers",
            PreFilterCode = CustomerStore.ActiveOnly,
            IsAddButtonVisible = false,
        }).ConfigureAwait(true);
        return null;
    }
}
