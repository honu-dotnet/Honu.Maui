namespace Honu.Maui.EntityFlow;

/// <summary>
/// Thrown when a store cannot reach its data source because the device is offline.
/// </summary>
public class EntityStoreOfflineException : InvalidOperationException
{
    /// <summary>
    /// Creates the exception.
    /// </summary>
    public EntityStoreOfflineException()
        : base("No internet connection.")
    {
    }

    /// <summary>
    /// Creates the exception with a message.
    /// </summary>
    public EntityStoreOfflineException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Creates the exception with a message and inner exception.
    /// </summary>
    public EntityStoreOfflineException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
