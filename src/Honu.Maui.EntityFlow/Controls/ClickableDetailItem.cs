using System.Windows.Input;

namespace Honu.Maui.EntityFlow.Controls;

/// <summary>
/// A <see cref="DetailItem"/> whose value is an <see cref="InteractiveLabel"/>: a phone number, an email
/// address, a link, a related entity (<see cref="InteractiveLabelAction.ShowDetail"/>) or a command.
/// </summary>
public class ClickableDetailItem : DetailItem
{
    /// <summary>
    /// Bindable property for <see cref="TapAction"/>.
    /// </summary>
    public static readonly BindableProperty TapActionProperty = BindableProperty.Create(
        nameof(TapAction), typeof(InteractiveLabelAction), typeof(ClickableDetailItem), InteractiveLabelAction.None,
        propertyChanged: (b, _, n) => ((ClickableDetailItem)b).InteractiveLabel.TapAction = (InteractiveLabelAction)n);

    /// <summary>
    /// Bindable property for <see cref="Command"/>.
    /// </summary>
    public static readonly BindableProperty CommandProperty = BindableProperty.Create(
        nameof(Command), typeof(ICommand), typeof(ClickableDetailItem),
        propertyChanged: (b, _, n) => ((ClickableDetailItem)b).InteractiveLabel.Command = (ICommand?)n);

    /// <summary>
    /// Bindable property for <see cref="CommandParameter"/>.
    /// </summary>
    public static readonly BindableProperty CommandParameterProperty = BindableProperty.Create(
        nameof(CommandParameter), typeof(object), typeof(ClickableDetailItem),
        propertyChanged: (b, _, n) => ((ClickableDetailItem)b).InteractiveLabel.CommandParameter = n);

    /// <summary>
    /// Bindable property for <see cref="Entity"/>.
    /// </summary>
    public static readonly BindableProperty EntityProperty = BindableProperty.Create(
        nameof(Entity), typeof(IModelEntity), typeof(ClickableDetailItem),
        propertyChanged: (b, _, n) => ((ClickableDetailItem)b).InteractiveLabel.Entity = (IModelEntity?)n);

    /// <summary>
    /// Creates the item.
    /// </summary>
    public ClickableDetailItem()
        : base(new InteractiveLabel())
    {
    }

    /// <summary>
    /// What tapping the value does.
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
    /// The value label.
    /// </summary>
    public InteractiveLabel InteractiveLabel => (InteractiveLabel)ValueLabel;
}
