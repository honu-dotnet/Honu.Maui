namespace Honu.Maui.Sample;

/// <summary>
/// Shows <see cref="AppShell"/>.
/// </summary>
public partial class App : Application
{
    private readonly AppShell _shell;

    public App(IServiceProvider services)
    {
        InitializeComponent();

        // Created after the resources are loaded; its pages use them.
        _shell = ActivatorUtilities.CreateInstance<AppShell>(services);
    }

    protected override Window CreateWindow(IActivationState? activationState) => new(_shell);
}
