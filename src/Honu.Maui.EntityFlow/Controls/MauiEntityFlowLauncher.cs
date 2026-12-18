namespace Honu.Maui.EntityFlow.Controls;

/// <summary>
/// Default <see cref="IEntityFlowLauncher"/> over MAUI Essentials.
/// </summary>
public sealed class MauiEntityFlowLauncher : IEntityFlowLauncher
{
    /// <summary>
    /// The shared instance.
    /// </summary>
    public static MauiEntityFlowLauncher Instance { get; } = new();

    /// <inheritdoc />
    public async Task<bool> TryOpenAsync(Uri uri)
    {
        try
        {
            return await Launcher.Default.TryOpenAsync(uri).ConfigureAwait(true);
        }
        catch (FeatureNotSupportedException)
        {
            return false;
        }
    }

    /// <inheritdoc />
    public bool TryDial(string number)
    {
        try
        {
            if (!PhoneDialer.Default.IsSupported)
            {
                return false;
            }

            PhoneDialer.Default.Open(number);
            return true;
        }
        catch (FeatureNotSupportedException)
        {
            return false;
        }
    }

    /// <inheritdoc />
    public Task CopyAsync(string text) => Clipboard.Default.SetTextAsync(text);
}
