using System.Windows.Input;

namespace Honu.Maui.EntityFlow.Controls;

/// <summary>
/// A label that acts on tap: a phone number, an email address, a link, the detail of a related entity, or
/// a command. <see cref="Command"/> takes priority over <see cref="TapAction"/>. The label is underlined
/// while it is interactive. Failures go to <see cref="IEntityFlowErrorHandler"/>.
/// </summary>
public class InteractiveLabel : Label
{
    /// <summary>
    /// Bindable property for <see cref="TapAction"/>.
    /// </summary>
    public static readonly BindableProperty TapActionProperty = BindableProperty.Create(
        nameof(TapAction), typeof(InteractiveLabelAction), typeof(InteractiveLabel), InteractiveLabelAction.None, propertyChanged: OnInteractivityChanged);

    /// <summary>
    /// Bindable property for <see cref="Command"/>.
    /// </summary>
    public static readonly BindableProperty CommandProperty = BindableProperty.Create(
        nameof(Command), typeof(ICommand), typeof(InteractiveLabel), propertyChanged: OnInteractivityChanged);

    /// <summary>
    /// Bindable property for <see cref="CommandParameter"/>.
    /// </summary>
    public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(
        nameof(CommandParameter), typeof(object), typeof(InteractiveLabel));

    /// <summary>
    /// Bindable property for <see cref="Entity"/>.
    /// </summary>
    public static readonly BindableProperty EntityProperty = BindableProperty.Create(
        nameof(Entity), typeof(IModelEntity), typeof(InteractiveLabel), propertyChanged: OnInteractivityChanged);

    /// <summary>
    /// Bindable property for <see cref="IsUnderlined"/>.
    /// </summary>
    public static readonly BindableProperty IsUnderlinedProperty = BindableProperty.Create(
        nameof(IsUnderlined), typeof(bool), typeof(InteractiveLabel), true, propertyChanged: OnInteractivityChanged);

    private bool _isRunning;

    /// <summary>
    /// Creates the label.
    /// </summary>
    public InteractiveLabel()
    {
        var tap = new TapGestureRecognizer();
        tap.Tapped += async (_, _) => await TapAsync().ConfigureAwait(true);
        GestureRecognizers.Add(tap);
        UpdateInteractivity();
    }

    /// <summary>
    /// What a tap does.
    /// </summary>
    public InteractiveLabelAction TapAction
    {
        get => (InteractiveLabelAction)GetValue(TapActionProperty);
        set => SetValue(TapActionProperty, value);
    }

    /// <summary>
    /// Command run on tap; takes priority over <see cref="TapAction"/>.
    /// </summary>
    public ICommand? Command
    {
        get => (ICommand?)GetValue(CommandProperty);
        set => SetValue(CommandProperty, value);
    }

    /// <summary>
    /// Parameter of <see cref="Command"/>.
    /// </summary>
    public object? CommandParameter
    {
        get => GetValue(CommandParameterProperty);
        set => SetValue(CommandParameterProperty, value);
    }

    /// <summary>
    /// The entity whose detail <see cref="InteractiveLabelAction.ShowDetail"/> opens.
    /// </summary>
    public IModelEntity? Entity
    {
        get => (IModelEntity?)GetValue(EntityProperty);
        set => SetValue(EntityProperty, value);
    }

    /// <summary>
    /// Whether the text is underlined while the label is interactive. Default true.
    /// </summary>
    public bool IsUnderlined
    {
        get => (bool)GetValue(IsUnderlinedProperty);
        set => SetValue(IsUnderlinedProperty, value);
    }

    /// <summary>
    /// Whether a tap does anything with the current values.
    /// </summary>
    public bool IsInteractive => Command is not null || TapAction switch
    {
        InteractiveLabelAction.None => false,
        InteractiveLabelAction.ShowDetail => Entity is not null,
        _ => !string.IsNullOrWhiteSpace(Text),
    };

    /// <summary>
    /// Services used instead of the handler's (tests).
    /// </summary>
    internal IServiceProvider? Services { get; set; }

    /// <inheritdoc />
    protected override void OnPropertyChanged(string? propertyName = null)
    {
        base.OnPropertyChanged(propertyName);

        if (propertyName == TextProperty.PropertyName)
        {
            UpdateInteractivity();
        }
    }

    /// <summary>
    /// Runs the tap action.
    /// </summary>
    internal async Task TapAsync()
    {
        if (_isRunning || !IsInteractive)
        {
            return;
        }

        _isRunning = true;
        var services = ControlServices.Resolve(this, Services);

        try
        {
            if (Command is { } command)
            {
                await ControlServices.ExecuteAsync(command, CommandParameter).ConfigureAwait(true);
                return;
            }

            var context = services?.GetService<EntityFlowContext>();
            var launcher = services?.GetService<IEntityFlowLauncher>() ?? MauiEntityFlowLauncher.Instance;
            var text = Text?.Trim() ?? string.Empty;

            switch (TapAction)
            {
                case InteractiveLabelAction.ShowDetail:
                    var navigator = context?.Navigator
                        ?? throw new InvalidOperationException("ShowDetail needs EntityFlow: call UseHonuEntityFlow at startup.");
                    await navigator.OpenDetailAsync(Entity!).ConfigureAwait(true);
                    break;

                case InteractiveLabelAction.Phone:
                    if (!launcher.TryDial(text))
                    {
                        await OfferCopyAsync(context, launcher, text, t => t.CannotDialMessage).ConfigureAwait(true);
                    }

                    break;

                case InteractiveLabelAction.Email:
                    if (!await launcher.TryOpenAsync(new Uri("mailto:" + text)).ConfigureAwait(true))
                    {
                        await OfferCopyAsync(context, launcher, text, t => t.CannotEmailMessage).ConfigureAwait(true);
                    }

                    break;

                case InteractiveLabelAction.Uri:
                    if (ToUri(text) is not { } uri || !await launcher.TryOpenAsync(uri).ConfigureAwait(true))
                    {
                        await OfferCopyAsync(context, launcher, text, t => t.CannotOpenLinkMessage).ConfigureAwait(true);
                    }

                    break;
            }
        }
        catch (Exception ex)
        {
            await ControlServices.ReportAsync(this, services, ex).ConfigureAwait(true);
        }
        finally
        {
            _isRunning = false;
        }
    }

    internal static Uri? ToUri(string text)
    {
        if (Uri.TryCreate(text, UriKind.Absolute, out var uri) && uri.Scheme is not ("file" or ""))
        {
            return uri;
        }

        return Uri.TryCreate("https://" + text, UriKind.Absolute, out uri) ? uri : null;
    }

    private static async Task OfferCopyAsync(EntityFlowContext? context, IEntityFlowLauncher launcher, string text, Func<EntityFlowTexts, string> message)
    {
        if (context is null)
        {
            return;
        }

        var texts = context.Options.Texts;

        if (await context.Dialogs.ConfirmAsync(texts.CannotOpenTitle, message(texts), texts.Copy, texts.Cancel).ConfigureAwait(true))
        {
            await launcher.CopyAsync(text).ConfigureAwait(true);
        }
    }

    private static void OnInteractivityChanged(BindableObject bindable, object oldValue, object newValue)
        => ((InteractiveLabel)bindable).UpdateInteractivity();

    private void UpdateInteractivity()
        => TextDecorations = IsInteractive && IsUnderlined ? TextDecorations.Underline : TextDecorations.None;
}
