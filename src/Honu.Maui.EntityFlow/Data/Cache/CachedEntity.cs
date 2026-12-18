namespace Honu.Maui.EntityFlow;

/// <summary>
/// An entity read from <see cref="IEntityCache"/> and when it was stored.
/// </summary>
public sealed record CachedEntity<TEntity>(TEntity Entity, DateTimeOffset CachedAt)
    where TEntity : class;
