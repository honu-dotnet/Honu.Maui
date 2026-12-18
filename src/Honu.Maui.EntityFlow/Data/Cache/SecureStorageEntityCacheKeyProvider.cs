using System.Security.Cryptography;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// Keeps a random key in <see cref="SecureStorage"/> (Keychain / Android Keystore).
/// </summary>
public sealed class SecureStorageEntityCacheKeyProvider : IEntityCacheKeyProvider
{
    private const string StorageKey = "honu.entitycache.key";

    private readonly ISecureStorage _storage;

    /// <summary>
    /// Creates the provider over <see cref="SecureStorage.Default"/>.
    /// </summary>
    public SecureStorageEntityCacheKeyProvider()
        : this(SecureStorage.Default)
    {
    }

    /// <summary>
    /// Creates the provider over <paramref name="storage"/>.
    /// </summary>
    public SecureStorageEntityCacheKeyProvider(ISecureStorage storage)
    {
        ArgumentNullException.ThrowIfNull(storage);
        _storage = storage;
    }

    /// <inheritdoc />
    public async ValueTask<byte[]> GetKeyAsync(CancellationToken cancellationToken = default)
    {
        if (await _storage.GetAsync(StorageKey).ConfigureAwait(false) is { Length: > 0 } stored)
        {
            try
            {
                var key = Convert.FromBase64String(stored);
                if (key.Length == FileEntityCache.KeySize)
                {
                    return key;
                }
            }
            catch (FormatException)
            {
            }
        }

        var created = RandomNumberGenerator.GetBytes(FileEntityCache.KeySize);
        await _storage.SetAsync(StorageKey, Convert.ToBase64String(created)).ConfigureAwait(false);
        return created;
    }

    /// <inheritdoc />
    public ValueTask ResetAsync(CancellationToken cancellationToken = default)
    {
        _storage.Remove(StorageKey);
        return ValueTask.CompletedTask;
    }
}
