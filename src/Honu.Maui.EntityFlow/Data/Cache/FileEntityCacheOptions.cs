using System.Text.Json;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// Settings of <see cref="FileEntityCache"/>.
/// </summary>
public sealed class FileEntityCacheOptions
{
    /// <summary>
    /// Folder of the cache files; default <c>honu-entity-cache</c> in <c>FileSystem.CacheDirectory</c>, which the
    /// operating system may clear when space runs low and which is not backed up.
    /// </summary>
    public string? Directory { get; set; }

    /// <summary>
    /// Most entities kept; the least recently used go first. Default 300.
    /// </summary>
    public int MaxEntries { get; set; } = 300;

    /// <summary>
    /// Most bytes kept on disk. Default 20 MB.
    /// </summary>
    public long MaxBytes { get; set; } = 20 * 1024 * 1024;

    /// <summary>
    /// Copies older than this are not returned and are deleted. Default 7 days.
    /// </summary>
    public TimeSpan MaxAge { get; set; } = TimeSpan.FromDays(7);

    /// <summary>
    /// How long index changes wait before they are written, so reads do not each write the index. Default 2 s.
    /// </summary>
    public TimeSpan IndexFlushDelay { get; set; } = TimeSpan.FromSeconds(2);

    /// <summary>
    /// Serializer for the entities; default <see cref="JsonSerializerDefaults.Web"/>. Use the options your
    /// OData client deserializes with, so a copy matches what the service returned.
    /// </summary>
    public JsonSerializerOptions JsonSerializerOptions { get; set; } = new(JsonSerializerDefaults.Web);

    /// <summary>
    /// Bump when the cached entity types change incompatibly; copies of another version are discarded. Default 1.
    /// </summary>
    public int SchemaVersion { get; set; } = 1;

    /// <summary>
    /// Clock; default <see cref="TimeProvider.System"/>.
    /// </summary>
    public TimeProvider TimeProvider { get; set; } = TimeProvider.System;
}
