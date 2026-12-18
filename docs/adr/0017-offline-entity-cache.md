# 0017. Offline copies of opened entities in an encrypted LRU cache on disk

- Status: Accepted
- Date: 2026-12-12

## Context

With the OData adapter, every detail reads the entity from the service. When the connection
drops, the detail cannot be opened at all, even for a record the user looked at a minute ago.
Users want to see at least what they have already seen, also after the app restarts.

Stores are transient (ADR 0013), so a cache cannot live in a store. Cached data belongs to the
signed-in user and stays on the device, so it must not be readable by others or outlive the user's
session. The libraries take no SQLite dependency today, and adding a native one to every app for a
cache that is only read while offline is not worth it.

## Decision

- Core (`Honu.Maui.EntityFlow`) defines `IEntityCache` (put, try-get, remove, list recent, clear),
  `CachedEntity<T>`, `ICachedEntitySession` (an edit session that may hold an offline copy) and
  `EntityStoreOfflineException`. These are adapter-agnostic.
- Core provides `FileEntityCache`, registered with `UseHonuEntityCache` as a singleton:
  - one file per entity in `FileSystem.CacheDirectory/honu-entity-cache`, named by a SHA-256 of entity
    set and JSON key, plus an index; writes are atomic (temp file and move);
  - least recently used entries are evicted over `MaxEntries` (300) or `MaxBytes` (20 MB); copies older
    than `MaxAge` (7 days) are not returned;
  - files and index are AES-256-CBC with HMAC-SHA256 under a random key in `SecureStorage`
    (`IEntityCacheKeyProvider`). AES-GCM is not used because it is not available on every MAUI platform;
  - anything that does not verify or deserialize (other key, damaged file, other `SchemaVersion`) is
    deleted and reads as "not cached";
  - storage failures are logged, never thrown, so the cache cannot break an online load;
  - `ClearAsync` deletes the cache's own files and always resets the key, so a file that could not be
    deleted is unreadable; apps call it when the user signs out.
- The OData store copies every entity it reads by key into the cache and removes it when the service
  says it no longer exists. After a save it stores the entity re-read from the service, or the saved one
  when that read fails. A connectivity failure is: no network, no response, a timeout, or
  408/502/503/504. Errors the service answered with (401, 403, 404, 500, …) never fall back.
  `ODataQueryOptions.UseOfflineCache(false)` turns caching off per entity type.
  - Opening an existing entity that fails with a connectivity failure opens the cached copy instead.
  - The first page of a list that fails with a connectivity failure shows the cached entities of the
    entity set, most recently used first, in one page (`EntityPage.IsOfflineCopy`). They are what has
    been opened, not what the query would return. `UseOfflineQuery` can apply prefilter, search and
    sort in memory. Later pages never come from the cache, so an online list is never mixed with
    cached entities. List pages are not written to the cache: they may be partial (`$select`) and
    would overwrite complete copies.
  - The client's own timeout is minutes (5 min per attempt, 3 retries), so a service that does not
    answer made lists spin. With the cache on, reads are cut off after `OfflineTimeout` (15 s) and count
    as a connectivity failure.
  - After a connectivity failure, reads go straight to the cache for `OfflineRetryInterval` (30 s),
    shared by all stores on the same client. Without that, every page and detail would wait for the
    timeout again. A read with nothing cached still asks the service, and any successful read ends
    the interval.
- A session opened from the cache has `ICachedEntitySession.CachedAt` set and refuses to save.
  `EntityDetailViewModel` exposes `CachedAt`/`IsOfflineCopy` and sets `IsEditable` false;
  `EntityEditViewModel` becomes not editable with `EntityFlowTexts.OfflineCopyNotEditable`.
  `EntityListViewModel.IsOfflineCopy` is set by an offline page and reset by a reload; `EntityListView`
  shows `OfflineText` while it is set.

## Consequences

- Details the user has seen open offline, read-only, also after a restart, and lists show them
  instead of spinning; pages can show a notice bound to `IsOfflineCopy` and `CachedAt`.
- A read slower than `OfflineTimeout` while the service is up also shows cached copies. Apps with
  slow queries raise the timeout or set it to null.
- Every online detail load also writes an encrypted file. The entity is serialized and
  encrypted on the calling thread, which may be the UI thread; the file is written asynchronously.
- Copies are snapshots serialized with `FileEntityCacheOptions.JsonSerializerOptions`; apps whose OData
  client uses custom serializer options should pass the same ones. Changing an entity type
  incompatibly needs a `SchemaVersion` bump, which discards old copies.
- Offline edits are not covered. An offline list holds only entities whose detail was opened.
- The XPO and EF adapters do not use the cache yet; they can adopt it through the same interfaces.
