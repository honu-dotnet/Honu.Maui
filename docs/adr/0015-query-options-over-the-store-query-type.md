# 0015. Query options are shared, generic over the store's query type; OData binds to its client's builder

- Status: Accepted
- Date: 2026-12-06

## Context

Every adapter translates `EntityQuery` (prefilter code, search text, filter object, sort key) into
its own query, and the registration API should look the same for all of them:
`AddSort`, `UseSearch`, `UseFilter`, `AddPreFilter`, with the first sort as the default.

XPO and EF both compose an `IQueryable<T>`, so they shared `QueryableQueryOptions<TEntity, TSelf>`.
OData did not. `ODataQueryOptions` repeated the same registry with raw `$filter`/`$orderby` strings,
because PanoramicData.OData.Client has no `IQueryable` provider. That left two problems:

- the same concept existed twice, with different shapes;
- the string form invited building `$filter` from user input by interpolation (`contains(Name,'{text}')`),
  which breaks on an apostrophe and lets the user change the query.

The client's `ODataQueryBuilder<T>` does offer typed `Filter(Expression<Func<T, bool>>)` and
`OrderBy(Expression<Func<T, object>>, bool)`. It encodes values itself (`O'Neil` becomes `'O''Neil'`),
combines repeated `Filter` calls with `and`, and chains repeated `OrderBy` calls.

## Decision

- The registry lives once in core: `EntityQueryOptions<TEntity, TQuery, TSelf>`, with delegates over
  `TQuery` and `ApplyFilters` / `ApplySort`. Paging stays with each store.
- `QueryableQueryOptions<TEntity, TSelf>` is that base with `TQuery = IQueryable<TEntity>` and adds
  `Apply` (filters, sort, `Skip`/`Take`). XPO, EF and in-memory stores use it unchanged.
- `ODataQueryOptions<TEntity>` is that base with `TQuery = ODataQueryBuilder<TEntity>`. The adapter
  is thus **bound to PanoramicData.OData.Client** in its public API. Raw-string overloads stay as
  shortcuts for clauses that have no typed form.
- Documentation and the AI guide use the typed forms. Interpolating user input into a raw string is
  documented as unsafe.

## Consequences

- One mental model and one set of method names for every adapter. Code that registers sorts and
  filters reads the same for XPO, EF and OData, apart from the lambda bodies.
- OData search and filter values are encoded by the client.
- The OData adapter cannot switch clients without changing `ODataQueryOptions`' public API. This was
  already true of the store and session (`ODataClient`). Switching clients would be a new major
  version of `Honu.Maui.EntityFlow.OData`, not a change hidden behind an abstraction.
- No translation layer from `IQueryable` to OData was written. That would be a query provider of
  our own, far more code than the problem justifies.
- Breaking for the OData adapter only: `BuildFilter` and `BuildOrderBy` are gone (`ApplyFilters` /
  `ApplySort` on a builder replace them). Acceptable before the first preview.
