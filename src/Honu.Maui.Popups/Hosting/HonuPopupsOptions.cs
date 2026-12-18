namespace Honu.Maui.Popups;

/// <summary>
/// Configuration of Honu.Maui.Popups, passed to <c>UseHonuPopups</c>.
/// </summary>
public class HonuPopupsOptions
{
    /// <summary>
    /// How long work runs before the wait form appears, so that quick work does not flash it. Default 300 ms.
    /// </summary>
    public TimeSpan WaitFormDelay { get; set; } = TimeSpan.FromMilliseconds(300);

    /// <summary>
    /// Creates the content of the wait form from its message.
    /// </summary>
    public Func<string, View> WaitFormView { get; set; } = message => new WaitFormView(message);
}
