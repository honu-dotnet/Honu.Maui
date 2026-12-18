namespace Honu.Maui.Wizard;

/// <summary>
/// A single step of a <see cref="WizardControl"/>. Any <see cref="View"/> can act as a step;
/// this class adds wizard-specific metadata (<see cref="StepId"/>, <see cref="Title"/>,
/// <see cref="IsSkipped"/>).
/// </summary>
public class WizardStep : ContentView
{
    #region StepId (string?)

    public static readonly BindableProperty StepIdProperty =
        BindableProperty.Create(
            nameof(StepId),
            typeof(string),
            typeof(WizardStep),
            default(string));

    /// <summary>
    /// Identifier of the step, independent of its position: indexes shift when steps are added to or
    /// removed from <see cref="WizardControl.Steps"/>.
    /// </summary>
    public string? StepId
    {
        get => (string?)GetValue(StepIdProperty);
        set => SetValue(StepIdProperty, value);
    }

    #endregion

    #region Title (string?)

    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(
            nameof(Title),
            typeof(string),
            typeof(WizardStep),
            default(string));

    /// <summary>
    /// Optional title of the step, surfaced via <see cref="WizardControl.CurrentStepTitle"/>.
    /// </summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    #endregion

    #region IsSkipped (bool)

    public static readonly BindableProperty IsSkippedProperty =
        BindableProperty.Create(
            nameof(IsSkipped),
            typeof(bool),
            typeof(WizardStep),
            false,
            propertyChanged: OnIsSkippedChanged);

    /// <summary>
    /// Whether <see cref="WizardControl.GoNextAsync"/> and <see cref="WizardControl.GoBackAsync"/>
    /// pass over this step.
    /// </summary>
    /// <remarks>
    /// The step keeps its place in <see cref="WizardControl.Steps"/>, its index and its place in the
    /// visual tree, so the property is safe to bind and a progress indicator stays stable.
    /// <para>
    /// A skipped step is not hidden: <see cref="WizardControl.GoToStepAsync(int)"/> still opens it, and
    /// a step skipped while it is shown stays until the user navigates away.
    /// </para>
    /// </remarks>
    public bool IsSkipped
    {
        get => (bool)GetValue(IsSkippedProperty);
        set => SetValue(IsSkippedProperty, value);
    }

    private static void OnIsSkippedChanged(BindableObject bindable, object oldValue, object newValue)
    {
        (bindable as WizardStep)?.FindOwner()?.OnStepSkippedChanged();
    }

    /// <summary>
    /// Walks up to the <see cref="WizardControl"/> hosting this step, or null when the step is
    /// not part of one.
    /// </summary>
    private WizardControl? FindOwner()
    {
        for (Element? element = Parent; element is not null; element = element.Parent)
        {
            if (element is WizardControl control)
            {
                return control;
            }
        }

        return null;
    }

    #endregion
}
