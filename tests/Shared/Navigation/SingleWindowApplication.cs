namespace Honu.Maui.Tests;

/// <summary>
/// Application with one window, so <see cref="Shell.Current"/> works without a platform.
/// </summary>
internal sealed class SingleWindowApplication : Application
{
    private readonly Page _root;

    public SingleWindowApplication(Page root)
    {
        _root = root;
        ((IApplication)this).CreateWindow(null);
    }

    protected override Window CreateWindow(IActivationState? activationState) => new(_root);
}
