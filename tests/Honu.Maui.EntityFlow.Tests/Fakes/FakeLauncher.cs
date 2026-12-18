using Honu.Maui.EntityFlow.Controls;

namespace Honu.Maui.Tests;

public sealed class FakeLauncher : IEntityFlowLauncher
{
    public bool CanOpen { get; set; }

    public bool CanDial { get; set; }

    public List<string> Opened { get; } = [];

    public List<string> Dialled { get; } = [];

    public List<string> Copied { get; } = [];

    public Task<bool> TryOpenAsync(Uri uri)
    {
        Opened.Add(uri.ToString());
        return Task.FromResult(CanOpen);
    }

    public bool TryDial(string number)
    {
        Dialled.Add(number);
        return CanDial;
    }

    public Task CopyAsync(string text)
    {
        Copied.Add(text);
        return Task.CompletedTask;
    }
}
