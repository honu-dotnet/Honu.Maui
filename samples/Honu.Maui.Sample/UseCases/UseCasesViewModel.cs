using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Honu.Maui.Sample;

/// <summary>
/// Menu of all registered use cases.
/// </summary>
public sealed class UseCasesViewModel : ObservableObject
{
    private string? _result;

    public UseCasesViewModel(IEnumerable<IUseCase> useCases)
    {
        Sections = useCases.GroupBy(u => u.Group).OrderBy(g => g.Key).Select(g => new UseCaseSection(g.Key, g)).ToList();
        RunCommand = new AsyncRelayCommand<IUseCase>(RunAsync);
    }

    public IReadOnlyList<UseCaseSection> Sections { get; }

    public IAsyncRelayCommand<IUseCase> RunCommand { get; }

    /// <summary>
    /// What the last use case returned.
    /// </summary>
    public string? Result
    {
        get => _result;
        private set => SetProperty(ref _result, value);
    }

    private async Task RunAsync(IUseCase? useCase)
    {
        if (useCase is not null)
        {
            Result = null;
            Result = await useCase.RunAsync().ConfigureAwait(true);
        }
    }
}
