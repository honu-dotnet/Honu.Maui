namespace Honu.Maui.EntityFlow.Controls;

/// <summary>
/// One captioned value on a detail page: a small <see cref="Title"/> above the <see cref="Text"/>.
/// The labels carry the style classes <c>HonuDetailItemTitle</c> and <c>HonuDetailItemText</c>.
/// </summary>
public class DetailItem : ContentView
{
    /// <summary>
    /// Bindable property for <see cref="Title"/>.
    /// </summary>
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title), typeof(string), typeof(DetailItem), propertyChanged: (b, _, n) => ((DetailItem)b).TitleLabel.Text = (string?)n);

    /// <summary>
    /// Bindable property for <see cref="Text"/>.
    /// </summary>
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text), typeof(string), typeof(DetailItem), propertyChanged: (b, _, n) => ((DetailItem)b).ValueLabel.Text = (string?)n);

    /// <summary>
    /// Bindable property for <see cref="ItemLabelTextColor"/>.
    /// </summary>
    public static readonly BindableProperty ItemLabelTextColorProperty = BindableProperty.Create(
        nameof(ItemLabelTextColor), typeof(Color), typeof(DetailItem), Colors.Gray,
        propertyChanged: (b, _, n) => ((DetailItem)b).TitleLabel.TextColor = (Color?)n);

    /// <summary>
    /// Bindable property for <see cref="ItemValueTextColor"/>.
    /// </summary>
    public static readonly BindableProperty ItemValueTextColorProperty = BindableProperty.Create(
        nameof(ItemValueTextColor), typeof(Color), typeof(DetailItem),
        propertyChanged: (b, _, n) => ((DetailItem)b).ValueLabel.TextColor = (Color?)n);

    /// <summary>
    /// Creates the item.
    /// </summary>
    public DetailItem()
        : this(new Label())
    {
    }

    /// <summary>
    /// Creates the item around a custom value label (see <see cref="ClickableDetailItem"/>).
    /// </summary>
    protected DetailItem(Label valueLabel)
    {
        ArgumentNullException.ThrowIfNull(valueLabel);
        TitleLabel = new Label { FontSize = 12, TextColor = ItemLabelTextColor, StyleClass = ["HonuDetailItemTitle"] };
        ValueLabel = valueLabel;
        ValueLabel.StyleClass = ["HonuDetailItemText"];
        ValueLabel.LineBreakMode = LineBreakMode.WordWrap;

        Content = new VerticalStackLayout
        {
            Padding = new Thickness(0, 6),
            Spacing = 2,
            Children = { TitleLabel, ValueLabel },
        };
    }

    /// <summary>
    /// Caption.
    /// </summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>
    /// Value.
    /// </summary>
    public string? Text
    {
        get => (string?)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>
    /// Caption colour; gray by default.
    /// </summary>
    public Color? ItemLabelTextColor
    {
        get => (Color?)GetValue(ItemLabelTextColorProperty);
        set => SetValue(ItemLabelTextColorProperty, value);
    }

    /// <summary>
    /// Value colour; the theme's label colour when null.
    /// </summary>
    public Color? ItemValueTextColor
    {
        get => (Color?)GetValue(ItemValueTextColorProperty);
        set => SetValue(ItemValueTextColorProperty, value);
    }

    /// <summary>
    /// The caption label.
    /// </summary>
    public Label TitleLabel { get; }

    /// <summary>
    /// The value label.
    /// </summary>
    public Label ValueLabel { get; }
}
