using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// <see cref="IEntityCache"/> on disk: one encrypted file per entity plus an encrypted index, least recently
/// used entities evicted over <see cref="FileEntityCacheOptions.MaxEntries"/> or <see cref="FileEntityCacheOptions.MaxBytes"/>.
/// Files are AES-256-CBC with HMAC-SHA256 (encrypt-then-MAC) under a key from <see cref="IEntityCacheKeyProvider"/>;
/// a file that does not verify (other key, damaged, other schema version) is deleted and reads as "not cached".
/// Storage failures are logged, never thrown.
/// </summary>
public sealed class FileEntityCache : IEntityCache, IAsyncDisposable
{
    /// <summary>
    /// Key length: 32 bytes for AES-256 and 32 for HMAC-SHA256.
    /// </summary>
    public const int KeySize = 64;

    private const string IndexFileName = "index.dat";
    private const string EntryExtension = ".entry";
    private const string TempExtension = ".tmp";
    private const int IvSize = 16;
    private const int MacSize = 32;

    private static readonly byte[] Magic = "HEC1"u8.ToArray();

    private readonly FileEntityCacheOptions _options;
    private readonly IEntityCacheKeyProvider _keys;
    private readonly ILogger _logger;
    private readonly SemaphoreSlim _gate = new(1, 1);

    private string? _directory;
    private Dictionary<string, EntityCacheIndexEntry>? _index;
    private byte[]? _key;
    private bool _dirty;
    private CancellationTokenSource? _flushCts;

    /// <summary>
    /// Creates the cache.
    /// </summary>
    public FileEntityCache(FileEntityCacheOptions options, IEntityCacheKeyProvider keys, ILogger<FileEntityCache>? logger = null)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentNullException.ThrowIfNull(keys);
        _options = options;
        _keys = keys;
        _logger = (ILogger?)logger ?? NullLogger.Instance;
    }

    /// <summary>
    /// Folder of the cache files. The default is resolved on first use, so that creating the cache (and the
    /// stores that take it) does not need the platform's file system, e.g. in unit tests.
    /// </summary>
    public string Directory => _directory ??= _options.Directory ?? Path.Combine(FileSystem.Current.CacheDirectory, "honu-entity-cache");

    /// <inheritdoc />
    public async ValueTask PutAsync<TEntity>(string entitySet, object key, TEntity entity, CancellationToken cancellationToken = default)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(entity);
        var id = EntryId(entitySet, key, out var keyJson);
        var now = _options.TimeProvider.GetUtcNow();

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (!await EnsureLoadedAsync(cancellationToken).ConfigureAwait(false))
            {
                return;
            }

            var payload = JsonSerializer.SerializeToElement(entity, _options.JsonSerializerOptions);
            var envelope = new EntityCacheEnvelope(_options.SchemaVersion, TypeName<TEntity>(), now, payload);
            var data = Protect(JsonSerializer.SerializeToUtf8Bytes(envelope));
            await WriteAtomicAsync(EntryPath(id), data, cancellationToken).ConfigureAwait(false);

            _index![id] = new EntityCacheIndexEntry { EntitySet = entitySet, Key = keyJson, Size = data.Length, CachedAt = now, LastAccess = now };
            Evict(now);
            MarkDirty();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Caching {EntitySet}({Key}) failed.", entitySet, keyJson);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <inheritdoc />
    public async ValueTask<CachedEntity<TEntity>?> TryGetAsync<TEntity>(string entitySet, object key, CancellationToken cancellationToken = default)
        where TEntity : class
    {
        var id = EntryId(entitySet, key, out var keyJson);

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (!await EnsureLoadedAsync(cancellationToken).ConfigureAwait(false) || !_index!.TryGetValue(id, out var entry))
            {
                return null;
            }

            var now = _options.TimeProvider.GetUtcNow();
            var cached = IsExpired(entry, now) ? null : await ReadAsync<TEntity>(id, cancellationToken).ConfigureAwait(false);
            if (cached is null)
            {
                DeleteEntry(id);
                return null;
            }

            entry.LastAccess = now;
            MarkDirty();
            return cached;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Reading {EntitySet}({Key}) from the cache failed.", entitySet, keyJson);
            return null;
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <inheritdoc />
    public async ValueTask RemoveAsync(string entitySet, object key, CancellationToken cancellationToken = default)
    {
        var id = EntryId(entitySet, key, out var keyJson);

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (await EnsureLoadedAsync(cancellationToken).ConfigureAwait(false))
            {
                DeleteEntry(id);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Removing {EntitySet}({Key}) from the cache failed.", entitySet, keyJson);
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<CachedEntity<TEntity>>> ListRecentAsync<TEntity>(string entitySet, CancellationToken cancellationToken = default)
        where TEntity : class
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entitySet);
        var result = new List<CachedEntity<TEntity>>();

        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            if (!await EnsureLoadedAsync(cancellationToken).ConfigureAwait(false))
            {
                return result;
            }

            var now = _options.TimeProvider.GetUtcNow();
            var ids = _index!.Where(e => e.Value.EntitySet == entitySet).OrderByDescending(e => e.Value.LastAccess).Select(e => e.Key).ToList();
            foreach (var id in ids)
            {
                var cached = IsExpired(_index![id], now) ? null : await ReadAsync<TEntity>(id, cancellationToken).ConfigureAwait(false);
                if (cached is null)
                {
                    DeleteEntry(id);
                }
                else
                {
                    result.Add(cached);
                }
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Listing {EntitySet} from the cache failed.", entitySet);
        }
        finally
        {
            _gate.Release();
        }

        return result;
    }

    /// <inheritdoc />
    public async ValueTask ClearAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            CancelScheduledFlush();
            _index = null;
            _key = null;
            _dirty = false;

            try
            {
                DeleteFiles();
            }
            finally
            {
                // A new key makes any file the delete missed unreadable.
                await _keys.ResetAsync(cancellationToken).ConfigureAwait(false);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Clearing the entity cache failed.");
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <summary>
    /// Writes pending index changes now, e.g. when the app goes to the background.
    /// </summary>
    public async Task FlushAsync(CancellationToken cancellationToken = default)
    {
        await _gate.WaitAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            CancelScheduledFlush();
            if (!_dirty || _index is null)
            {
                return;
            }

            await WriteAtomicAsync(IndexPath, Protect(JsonSerializer.SerializeToUtf8Bytes(_index)), cancellationToken).ConfigureAwait(false);
            _dirty = false;
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning(ex, "Writing the entity cache index failed.");
        }
        finally
        {
            _gate.Release();
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync() => await FlushAsync().ConfigureAwait(false);

    private string IndexPath => Path.Combine(Directory, IndexFileName);

    private string EntryPath(string id) => Path.Combine(Directory, id + EntryExtension);

    private static string TypeName<TEntity>() => typeof(TEntity).FullName ?? typeof(TEntity).Name;

    private static string EntryId(string entitySet, object key, out string keyJson)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entitySet);
        ArgumentNullException.ThrowIfNull(key);
        keyJson = JsonSerializer.Serialize(key, key.GetType());
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(entitySet + "\n" + keyJson)));
    }

    private bool IsExpired(EntityCacheIndexEntry entry, DateTimeOffset now) => now - entry.CachedAt > _options.MaxAge;

    /// <summary>
    /// Loads the index on first use and reconciles it with the files. Called under the gate.
    /// </summary>
    private async ValueTask<bool> EnsureLoadedAsync(CancellationToken cancellationToken)
    {
        if (_index is not null)
        {
            return true;
        }

        _key ??= await _keys.GetKeyAsync(cancellationToken).ConfigureAwait(false);
        if (_key.Length != KeySize)
        {
            throw new CryptographicException($"The entity cache key must be {KeySize} bytes.");
        }

        System.IO.Directory.CreateDirectory(Directory);

        Dictionary<string, EntityCacheIndexEntry>? index = null;
        if (File.Exists(IndexPath) && Unprotect(await File.ReadAllBytesAsync(IndexPath, cancellationToken).ConfigureAwait(false)) is { } plain)
        {
            try
            {
                index = JsonSerializer.Deserialize<Dictionary<string, EntityCacheIndexEntry>>(plain);
            }
            catch (JsonException)
            {
            }
        }

        index ??= [];
        var changed = false;

        foreach (var id in index.Keys.Where(id => !File.Exists(EntryPath(id))).ToList())
        {
            index.Remove(id);
            changed = true;
        }

        foreach (var file in System.IO.Directory.EnumerateFiles(Directory).ToList())
        {
            var name = Path.GetFileName(file);
            var orphan = (name.EndsWith(TempExtension, StringComparison.Ordinal) && IsCacheFile(name))
                || (name.EndsWith(EntryExtension, StringComparison.Ordinal) && !index.ContainsKey(Path.GetFileNameWithoutExtension(name)));
            if (orphan)
            {
                TryDelete(file);
                changed = true;
            }
        }

        _index = index;
        if (changed)
        {
            MarkDirty();
        }

        return true;
    }

    private async Task<CachedEntity<TEntity>?> ReadAsync<TEntity>(string id, CancellationToken cancellationToken)
        where TEntity : class
    {
        var path = EntryPath(id);
        if (!File.Exists(path) || Unprotect(await File.ReadAllBytesAsync(path, cancellationToken).ConfigureAwait(false)) is not { } plain)
        {
            return null;
        }

        try
        {
            var envelope = JsonSerializer.Deserialize<EntityCacheEnvelope>(plain);
            if (envelope is null || envelope.Version != _options.SchemaVersion || envelope.Type != TypeName<TEntity>())
            {
                return null;
            }

            return envelope.Payload.Deserialize<TEntity>(_options.JsonSerializerOptions) is { } entity
                ? new CachedEntity<TEntity>(entity, envelope.CachedAt)
                : null;
        }
        catch (Exception ex) when (ex is JsonException or NotSupportedException)
        {
            _logger.LogInformation(ex, "Discarding an unreadable entity cache file.");
            return null;
        }
    }

    /// <summary>
    /// Drops expired entries, then the least recently used ones over the limits.
    /// </summary>
    private void Evict(DateTimeOffset now)
    {
        foreach (var id in _index!.Where(e => IsExpired(e.Value, now)).Select(e => e.Key).ToList())
        {
            DeleteEntry(id);
        }

        var total = _index!.Values.Sum(e => e.Size);
        if (_index.Count <= _options.MaxEntries && total <= _options.MaxBytes)
        {
            return;
        }

        foreach (var (id, entry) in _index.OrderBy(e => e.Value.LastAccess).ToList())
        {
            if (_index.Count <= _options.MaxEntries && total <= _options.MaxBytes)
            {
                break;
            }

            total -= entry.Size;
            DeleteEntry(id);
        }
    }

    /// <summary>
    /// Deletes the cache's own files, and the folder when nothing else is in it: the app may have chosen a folder
    /// with other data.
    /// </summary>
    private void DeleteFiles()
    {
        if (!System.IO.Directory.Exists(Directory))
        {
            return;
        }

        foreach (var file in System.IO.Directory.EnumerateFiles(Directory).Where(f => IsCacheFile(Path.GetFileName(f))).ToList())
        {
            TryDelete(file);
        }

        if (!System.IO.Directory.EnumerateFileSystemEntries(Directory).Any())
        {
            System.IO.Directory.Delete(Directory);
        }
    }

    private static bool IsCacheFile(string name)
    {
        if (name.EndsWith(TempExtension, StringComparison.Ordinal))
        {
            name = name[..^TempExtension.Length];
        }

        return name == IndexFileName || name.EndsWith(EntryExtension, StringComparison.Ordinal);
    }

    private void DeleteEntry(string id)
    {
        if (_index!.Remove(id))
        {
            MarkDirty();
        }

        TryDelete(EntryPath(id));
    }

    private void TryDelete(string path)
    {
        try
        {
            File.Delete(path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            _logger.LogWarning(ex, "Deleting {Path} failed.", path);
        }
    }

    private void MarkDirty()
    {
        _dirty = true;
        if (_flushCts is null)
        {
            _flushCts = new CancellationTokenSource();
            _ = FlushLaterAsync(_flushCts.Token);
        }
    }

    private void CancelScheduledFlush()
    {
        _flushCts?.Cancel();
        _flushCts?.Dispose();
        _flushCts = null;
    }

    private async Task FlushLaterAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(_options.IndexFlushDelay, _options.TimeProvider, cancellationToken).ConfigureAwait(false);
            await FlushAsync(CancellationToken.None).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
        }
    }

    private static async Task WriteAtomicAsync(string path, byte[] data, CancellationToken cancellationToken)
    {
        var temp = path + TempExtension;
        await File.WriteAllBytesAsync(temp, data, cancellationToken).ConfigureAwait(false);
        File.Move(temp, path, overwrite: true);
    }

    /// <summary>
    /// Magic, IV, AES-256-CBC ciphertext, then HMAC-SHA256 over everything before it.
    /// </summary>
    private byte[] Protect(byte[] plain)
    {
        using var aes = Aes.Create();
        aes.Key = _key![..32];
        var iv = RandomNumberGenerator.GetBytes(IvSize);
        var cipher = aes.EncryptCbc(plain, iv);

        var data = new byte[Magic.Length + IvSize + cipher.Length + MacSize];
        Magic.CopyTo(data, 0);
        iv.CopyTo(data, Magic.Length);
        cipher.CopyTo(data, Magic.Length + IvSize);
        var signed = data.AsSpan(0, data.Length - MacSize);
        HMACSHA256.HashData(_key.AsSpan(32), signed, data.AsSpan(data.Length - MacSize));
        return data;
    }

    private byte[]? Unprotect(byte[] data)
    {
        if (data.Length < Magic.Length + IvSize + 16 + MacSize || !data.AsSpan(0, Magic.Length).SequenceEqual(Magic))
        {
            return null;
        }

        var signed = data.AsSpan(0, data.Length - MacSize);
        Span<byte> mac = stackalloc byte[MacSize];
        HMACSHA256.HashData(_key!.AsSpan(32), signed, mac);
        if (!CryptographicOperations.FixedTimeEquals(mac, data.AsSpan(data.Length - MacSize)))
        {
            return null;
        }

        try
        {
            using var aes = Aes.Create();
            aes.Key = _key![..32];
            return aes.DecryptCbc(data.AsSpan(Magic.Length + IvSize, data.Length - Magic.Length - IvSize - MacSize), data.AsSpan(Magic.Length, IvSize));
        }
        catch (CryptographicException)
        {
            return null;
        }
    }
}
