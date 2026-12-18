using System.ComponentModel;

namespace Honu.Maui.Wizard;

/// <summary>
/// Raised before the wizard navigates between steps. Set <see cref="CancelEventArgs.Cancel"/>
/// to true to prevent the navigation (e.g. when step validation fails).
/// </summary>
/// <remarks>
/// A handler that awaits something (a server check, a confirmation dialog) takes a deferral with
/// <see cref="GetDeferral"/> and completes it after setting <see cref="CancelEventArgs.Cancel"/>.
/// A synchronous handler needs none.
/// </remarks>
public class WizardNavigatingEventArgs : CancelEventArgs
{
    private List<WizardDeferral>? _deferrals;

    public WizardNavigatingEventArgs(
        WizardStepInfo? navigatingFrom,
        WizardStepInfo navigatingTo,
        WizardNavigationDirection direction)
    {
        NavigatingFrom = navigatingFrom;
        NavigatingTo = navigatingTo;
        Direction = direction;
    }

    #region NavigatingFrom (WizardStepInfo?)

    /// <summary>
    /// The step being left, including its index and <see cref="WizardStepInfo.StepId"/>.
    /// Null when no step is visible yet.
    /// </summary>
    public WizardStepInfo? NavigatingFrom { get; }

    #endregion

    #region NavigatingTo (WizardStepInfo)

    /// <summary>
    /// The step being navigated to, including its index and <see cref="WizardStepInfo.StepId"/>.
    /// </summary>
    public WizardStepInfo NavigatingTo { get; }

    #endregion

    #region Direction (WizardNavigationDirection)

    /// <summary>
    /// Direction of the navigation request.
    /// </summary>
    public WizardNavigationDirection Direction { get; }

    #endregion

    /// <summary>
    /// Takes a deferral, so the wizard waits for this handler before acting on
    /// <see cref="CancelEventArgs.Cancel"/>.
    /// </summary>
    /// <remarks>
    /// Call it before the handler's first <c>await</c>; later the wizard has already moved on. Several
    /// handlers may each take their own, the navigation continues when all are complete.
    /// </remarks>
    public WizardDeferral GetDeferral()
    {
        var deferral = new WizardDeferral();
        (_deferrals ??= []).Add(deferral);
        return deferral;
    }

    /// <summary>
    /// Completes once every deferral taken during the event has been completed.
    /// </summary>
    internal Task WaitForDeferralsAsync()
        => _deferrals is null || _deferrals.Count == 0
            ? Task.CompletedTask
            : Task.WhenAll(_deferrals.ConvertAll(deferral => deferral.Completion));
}
