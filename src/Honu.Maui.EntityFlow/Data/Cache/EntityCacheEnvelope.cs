using System.Text.Json;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// Content of one cache file: the entity as JSON and what is needed to decide whether it can still be read.
/// </summary>
internal sealed record EntityCacheEnvelope(int Version, string Type, DateTimeOffset CachedAt, JsonElement Payload);
