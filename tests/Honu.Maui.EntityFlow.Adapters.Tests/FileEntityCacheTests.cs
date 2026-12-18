using System.Text;
using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class FileEntityCacheTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "honu-cache-tests", Guid.NewGuid().ToString("N"));
    private readonly TestKeys _keys = new();
    private readonly ManualTime _time = new();

    public void Dispose()
    {
        if (Directory.Exists(_directory))
        {
            Directory.Delete(_directory, recursive: true);
        }
    }

    private FileEntityCache Create(Action<FileEntityCacheOptions>? configure = null, IEntityCacheKeyProvider? keys = null)
    {
        var options = new FileEntityCacheOptions { Directory = _directory, TimeProvider = _time, IndexFlushDelay = TimeSpan.FromHours(1) };
        configure?.Invoke(options);
        return new FileEntityCache(options, keys ?? _keys);
    }

    [Fact]
    public async Task Get_returns_a_copy_as_it_was_stored()
    {
        var cache = Create();
        var apple = new Product { Id = 1, Name = "Apple" };
        await cache.PutAsync("Products", 1, apple);
        apple.Name = "Changed";

        var cached = await cache.TryGetAsync<Product>("Products", 1);

        Assert.NotNull(cached);
        Assert.NotSame(apple, cached.Entity);
        Assert.Equal("Apple", cached.Entity.Name);
        Assert.Equal(_time.Now, cached.CachedAt);
        Assert.Null(await cache.TryGetAsync<Product>("Products", 2));
        Assert.Null(await cache.TryGetAsync<Product>("Other", 1));
    }

    [Fact]
    public async Task Entries_survive_a_restart()
    {
        var cache = Create();
        await cache.PutAsync("Products", 1, new Product { Id = 1, Name = "Apple" });
        await cache.FlushAsync();

        var reopened = Create();
        Assert.Equal("Apple", (await reopened.TryGetAsync<Product>("Products", 1))?.Entity.Name);
    }

    [Fact]
    public async Task Least_recently_used_entry_is_evicted()
    {
        var cache = Create(o => o.MaxEntries = 2);
        await cache.PutAsync("Products", 1, new Product { Id = 1, Name = "Apple" });
        _time.Now += TimeSpan.FromMinutes(1);
        await cache.PutAsync("Products", 2, new Product { Id = 2, Name = "Banana" });
        _time.Now += TimeSpan.FromMinutes(1);
        Assert.NotNull(await cache.TryGetAsync<Product>("Products", 1));
        _time.Now += TimeSpan.FromMinutes(1);
        await cache.PutAsync("Products", 3, new Product { Id = 3, Name = "Cherry" });

        Assert.NotNull(await cache.TryGetAsync<Product>("Products", 1));
        Assert.Null(await cache.TryGetAsync<Product>("Products", 2));
        Assert.NotNull(await cache.TryGetAsync<Product>("Products", 3));
        Assert.Equal(2, Directory.GetFiles(_directory, "*.entry").Length);
    }

    [Fact]
    public async Task Byte_limit_evicts_too()
    {
        var cache = Create(o => o.MaxBytes = 1);
        await cache.PutAsync("Products", 1, new Product { Id = 1, Name = "Apple" });
        Assert.Null(await cache.TryGetAsync<Product>("Products", 1));
    }

    [Fact]
    public async Task Expired_entries_are_not_returned()
    {
        var cache = Create(o => o.MaxAge = TimeSpan.FromHours(1));
        await cache.PutAsync("Products", 1, new Product { Id = 1, Name = "Apple" });
        _time.Now += TimeSpan.FromHours(2);

        Assert.Null(await cache.TryGetAsync<Product>("Products", 1));
        Assert.Empty(Directory.GetFiles(_directory, "*.entry"));
    }

    [Fact]
    public async Task Files_are_encrypted_and_unreadable_with_another_key()
    {
        var cache = Create();
        await cache.PutAsync("Products", 1, new Product { Id = 1, Name = "Pomegranate" });
        await cache.FlushAsync();

        foreach (var file in Directory.GetFiles(_directory))
        {
            Assert.DoesNotContain("Pomegranate", Encoding.UTF8.GetString(await File.ReadAllBytesAsync(file)));
        }

        var otherKey = Create(keys: new TestKeys());
        Assert.Null(await otherKey.TryGetAsync<Product>("Products", 1));
    }

    [Fact]
    public async Task Tampered_file_is_discarded()
    {
        var cache = Create();
        await cache.PutAsync("Products", 1, new Product { Id = 1, Name = "Apple" });
        var file = Assert.Single(Directory.GetFiles(_directory, "*.entry"));
        var bytes = await File.ReadAllBytesAsync(file);
        bytes[30] ^= 0xFF;
        await File.WriteAllBytesAsync(file, bytes);

        Assert.Null(await cache.TryGetAsync<Product>("Products", 1));
        Assert.False(File.Exists(file));
    }

    [Fact]
    public async Task Other_schema_version_is_discarded()
    {
        var cache = Create();
        await cache.PutAsync("Products", 1, new Product { Id = 1, Name = "Apple" });
        await cache.FlushAsync();

        var upgraded = Create(o => o.SchemaVersion = 2);
        Assert.Null(await upgraded.TryGetAsync<Product>("Products", 1));
    }

    [Fact]
    public async Task Remove_list_and_clear()
    {
        var cache = Create();
        await cache.PutAsync("Products", 1, new Product { Id = 1, Name = "Apple" });
        _time.Now += TimeSpan.FromMinutes(1);
        await cache.PutAsync("Products", 2, new Product { Id = 2, Name = "Banana" });
        _time.Now += TimeSpan.FromMinutes(1);
        await cache.PutAsync("Products", 3, new Product { Id = 3, Name = "Cherry" });

        await cache.RemoveAsync("Products", 3);
        Assert.Equal(["Banana", "Apple"], (await cache.ListRecentAsync<Product>("Products")).Select(c => c.Entity.Name));

        await cache.ClearAsync();
        Assert.False(Directory.Exists(_directory));
        Assert.Equal(1, _keys.Resets);
        Assert.Null(await cache.TryGetAsync<Product>("Products", 1));
    }

    [Fact]
    public async Task Clear_resets_the_key_even_when_a_file_cannot_be_deleted()
    {
        var cache = Create();
        await cache.PutAsync("Products", 1, new Product { Id = 1, Name = "Apple" });
        var file = Assert.Single(Directory.GetFiles(_directory, "*.entry"));

        // An open file cannot be deleted on Windows; elsewhere the delete succeeds and the key is reset too.
        await using (File.Open(file, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            await cache.ClearAsync();
        }

        Assert.Equal(1, _keys.Resets);
    }

    [Fact]
    public async Task Files_of_the_app_in_the_same_folder_are_left_alone()
    {
        Directory.CreateDirectory(_directory);
        var database = Path.Combine(_directory, "app.db");
        var temporary = Path.Combine(_directory, "upload.tmp");
        await File.WriteAllTextAsync(database, "data");
        await File.WriteAllTextAsync(temporary, "data");

        var cache = Create();
        await cache.PutAsync("Products", 1, new Product { Id = 1, Name = "Apple" });
        await cache.FlushAsync();
        await cache.ClearAsync();

        Assert.Equal([database, temporary], Directory.GetFiles(_directory).Order());
    }

    [Fact]
    public async Task Composite_and_string_keys_work()
    {
        var cache = Create();
        await cache.PutAsync("Products", new { Shop = 1, Code = "A/1" }, new Product { Id = 1, Name = "Apple" });
        await cache.PutAsync("Products", "a:b?c", new Product { Id = 2, Name = "Banana" });

        Assert.Equal("Apple", (await cache.TryGetAsync<Product>("Products", new { Shop = 1, Code = "A/1" }))?.Entity.Name);
        Assert.Equal("Banana", (await cache.TryGetAsync<Product>("Products", "a:b?c"))?.Entity.Name);
    }
}
