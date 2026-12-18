namespace Honu.Maui.Wizard;

/// <summary>
/// Makes the wizard wait for an asynchronous <see cref="WizardControl.Navigating"/> handler.
/// Obtained from <see cref="WizardNavigatingEventArgs.GetDeferral"/>; the wizard reads
/// <see cref="System.ComponentModel.CancelEventArgs.Cancel"/> once every deferral is completed.
/// </summary>
/// <remarks>
/// A deferral that is never completed blocks the navigation for good. Take it with <c>using</c>, or
/// complete it in a <c>finally</c>. Completing it twice is harmless.
/// </remarks>
public sealed class WizardDeferral : IDisposable
{
    #region Completion (Task)

    private readonly TaskCompletionSource _completion =
        new(TaskCreationOptions.RunContinuationsAsynchronously);

    /// <summary>
    /// Completes when the handler releases the deferral.
    /// </summary>
    internal Task Completion => _completion.Task;

    #endregion

    /// <summary>
    /// Releases the wizard to act on the handler's decision.
    /// </summary>
    public void Complete() => _completion.TrySetResult();

    /// <summary>
    /// Same as <see cref="Complete"/>, so the deferral can be scoped with <c>using</c>.
    /// </summary>
    public void Dispose() => Complete();
}
