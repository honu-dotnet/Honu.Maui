namespace Honu.Maui.Popups;

/// <summary>
/// Blocks the app with a message while work is running. The form appears only when the work takes longer than a
/// short delay and always closes with it, also when the work fails. Implemented by the Honu.Maui.Popups package.
/// Navigate after the work, not in it: the form is still open.
/// </summary>
public interface IWaitForm
{
    /// <summary>
    /// Runs <paramref name="work"/>; its exceptions go to the caller.
    /// </summary>
    Task RunAsync(string message, Func<Task> work);

    /// <summary>
    /// Runs <paramref name="work"/> and returns its result; its exceptions go to the caller.
    /// </summary>
    Task<T> RunAsync<T>(string message, Func<Task<T>> work);
}
