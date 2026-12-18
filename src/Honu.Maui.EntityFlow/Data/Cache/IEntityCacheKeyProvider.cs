namespace Honu.Maui.EntityFlow;

/// <summary>
/// Supplies the key <see cref="FileEntityCache"/> encrypts its files with.
/// </summary>
public interface IEntityCacheKeyProvider
{
    /// <summary>
    /// Returns the key (<see cref="FileEntityCache.KeySize"/> bytes), creating one when there is none.
    /// </summary>
    ValueTask<byte[]> GetKeyAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Discards the key, so files written with it can no longer be read.
    /// </summary>
    ValueTask ResetAsync(CancellationToken cancellationToken = default);
}
