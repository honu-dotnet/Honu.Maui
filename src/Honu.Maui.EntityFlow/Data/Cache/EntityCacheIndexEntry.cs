namespace Honu.Maui.EntityFlow;

/// <summary>
/// One entity in the index of <see cref="FileEntityCache"/>.
/// </summary>
internal sealed class EntityCacheIndexEntry
{
    public string EntitySet { get; set; } = string.Empty;

    public string Key { get; set; } = string.Empty;

    public long Size { get; set; }

    public DateTimeOffset CachedAt { get; set; }

    public DateTimeOffset LastAccess { get; set; }
}
