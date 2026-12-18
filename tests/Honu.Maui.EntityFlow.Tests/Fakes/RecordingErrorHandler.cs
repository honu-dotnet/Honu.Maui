using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class RecordingErrorHandler : IEntityFlowErrorHandler
{
    public List<Exception> Errors { get; } = [];

    public ValueTask HandleAsync(Exception exception, Page? page)
    {
        Errors.Add(exception);
        return ValueTask.CompletedTask;
    }
}
