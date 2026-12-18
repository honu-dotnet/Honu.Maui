namespace Honu.Maui.EntityFlow;

/// <summary>
/// Implemented by edit sessions that may hold an offline copy. A session with <see cref="CachedAt"/> set
/// shows data from <see cref="IEntityCache"/> and cannot be saved.
/// </summary>
public interface ICachedEntitySession
{
    /// <summary>
    /// When the offline copy was stored; null when the entity was loaded from the data source.
    /// </summary>
    DateTimeOffset? CachedAt { get; }
}
