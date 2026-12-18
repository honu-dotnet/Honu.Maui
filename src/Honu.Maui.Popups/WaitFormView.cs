namespace Honu.Maui.Popups;

/// <summary>
/// Default look of the wait form: an activity indicator and a message.
/// </summary>
internal sealed class WaitFormView : HorizontalStackLayout
{
    public WaitFormView(string message)
    {
        Spacing = 16;
        Padding = 8;

        // The popup is white or black by the theme of the app.
        var label = new Label { Text = message, VerticalOptions = LayoutOptions.Center };
        label.SetAppThemeColor(Label.TextColorProperty, Colors.Black, Colors.White);

        Children.Add(new ActivityIndicator { IsRunning = true, VerticalOptions = LayoutOptions.Center });
        Children.Add(label);
    }
}
