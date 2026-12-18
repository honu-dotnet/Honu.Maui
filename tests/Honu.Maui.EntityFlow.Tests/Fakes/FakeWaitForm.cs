using Honu.Maui.Popups;

namespace Honu.Maui.Tests;

/// <summary>
/// Records the messages and lets a test look at the state when the form opens and closes.
/// </summary>
public sealed class FakeWaitForm : IWaitForm
{
    public List<string> Messages { get; } = [];

    public Action? Opened { get; set; }

    public Action? Closed { get; set; }

    public Task RunAsync(string message, Func<Task> work) => throw new NotSupportedException();

    public async Task<T> RunAsync<T>(string message, Func<Task<T>> work)
    {
        Messages.Add(message);
        Opened?.Invoke();

        try
        {
            return await work();
        }
        finally
        {
            Closed?.Invoke();
        }
    }
}
