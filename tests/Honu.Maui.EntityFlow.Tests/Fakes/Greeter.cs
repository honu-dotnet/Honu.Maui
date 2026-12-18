namespace Honu.Maui.Tests;

/// <summary>
/// An app service, injected into view models and pages by <c>CreatePage</c>.
/// </summary>
public sealed class Greeter
{
    public string Greet(string name) => "Hello " + name;
}
