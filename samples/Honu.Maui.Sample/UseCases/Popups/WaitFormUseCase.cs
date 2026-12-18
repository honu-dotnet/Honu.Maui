using Honu.Maui.Popups;

namespace Honu.Maui.Sample;

/// <summary>
/// Runs long work under the wait form. Quick work would not show the form at all.
/// </summary>
public sealed class WaitFormUseCase(IWaitForm waitForm) : IUseCase
{
    public UseCaseGroup Group => UseCaseGroup.Popups;

    public string Title => "Wait form";

    public string Description => "Blocks the app while three seconds of work run";

    public Task<string?> RunAsync() => waitForm.RunAsync<string?>("Working…", async () =>
    {
        await Task.Delay(TimeSpan.FromSeconds(3)).ConfigureAwait(true);
        return "Done.";
    });
}
