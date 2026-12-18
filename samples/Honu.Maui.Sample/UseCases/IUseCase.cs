namespace Honu.Maui.Sample;

/// <summary>
/// One entry of <see cref="UseCasesPage"/>. Each implementation shows how to start one feature;
/// register it with <c>AddUseCase</c>.
/// </summary>
public interface IUseCase
{
    UseCaseGroup Group { get; }

    string Title { get; }

    string Description { get; }

    /// <summary>
    /// Runs the use case. Returns a text to show in the menu, or null.
    /// </summary>
    Task<string?> RunAsync();
}
