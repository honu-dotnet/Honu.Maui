namespace Honu.Maui.Sample;

/// <summary>
/// Page opened by its route. Shell creates it and sets <see cref="Greeting"/>.
/// </summary>
[QueryProperty(nameof(Greeting), nameof(Greeting))]
public sealed class RoutePage : ContentPage
{
    private readonly Label _label = new() { Margin = 24, FontSize = 20 };

    public RoutePage()
    {
        Title = "Shell route";
        Content = _label;
    }

    public string? Greeting
    {
        get => _label.Text;
        set => _label.Text = value;
    }
}
