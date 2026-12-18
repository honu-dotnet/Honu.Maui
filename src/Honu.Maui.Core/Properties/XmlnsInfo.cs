// Every Honu package maps its C# namespaces to one XAML namespace, so an app needs a single "honu" prefix.
// The URI is public API.

[assembly: XmlnsDefinition("http://schemas.slachta.eu/honu/maui", "Honu.Maui.Navigation")]
[assembly: XmlnsDefinition("http://schemas.slachta.eu/honu/maui", "Honu.Maui.Toolbar")]
[assembly: XmlnsDefinition("http://schemas.slachta.eu/honu/maui", "Honu.Maui.Wizard")]
[assembly: Microsoft.Maui.Controls.XmlnsPrefix("http://schemas.slachta.eu/honu/maui", "honu")]
