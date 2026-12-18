namespace Honu.Maui.EntityFlow.Controls;

/// <summary>
/// Opens links, dials and copies text for <see cref="InteractiveLabel"/>. The default uses MAUI
/// Essentials; register your own implementation in the service collection to replace it (e.g. in tests).
/// </summary>
public interface IEntityFlowLauncher
{
    /// <summary>
    /// Opens <paramref name="uri"/> (http, https, mailto...); false when nothing can open it.
    /// </summary>
    Task<bool> TryOpenAsync(Uri uri);

    /// <summary>
    /// Opens the dialer with <paramref name="number"/>; false when the device cannot dial.
    /// </summary>
    bool TryDial(string number);

    /// <summary>
    /// Copies <paramref name="text"/> to the clipboard.
    /// </summary>
    Task CopyAsync(string text);
}
