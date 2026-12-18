using System.Security.Cryptography;
using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

internal sealed class TestKeys : IEntityCacheKeyProvider
{
    public byte[] Key { get; private set; } = RandomNumberGenerator.GetBytes(FileEntityCache.KeySize);

    public int Resets { get; private set; }

    public ValueTask<byte[]> GetKeyAsync(CancellationToken cancellationToken = default) => ValueTask.FromResult(Key);

    public ValueTask ResetAsync(CancellationToken cancellationToken = default)
    {
        Key = RandomNumberGenerator.GetBytes(FileEntityCache.KeySize);
        Resets++;
        return ValueTask.CompletedTask;
    }
}
