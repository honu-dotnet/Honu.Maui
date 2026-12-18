using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class FakeDialogs : IEntityFlowDialogService
{
    public string? Choice { get; set; }

    public bool Confirm { get; set; }

    public int ConfirmCount { get; private set; }

    public Task<string?> ChooseAsync(string title, string cancel, IReadOnlyList<string> options) => Task.FromResult(Choice);

    public Task<bool> ConfirmAsync(string title, string message, string accept, string cancel)
    {
        ConfirmCount++;
        return Task.FromResult(Confirm);
    }
}
