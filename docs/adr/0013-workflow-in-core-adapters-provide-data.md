# 0013. Workflow transitions live in EntityFlow core; adapters provide data only

- Status: Accepted
- Date: 2026-11-25

## Context

When every persistence flavour implements the workflow inside its own view models:

- the list view model pushes the detail page on selection and the edit page on Add, both looked
  up through the provider registry;
- the detail view model pushes the edit page;
- the edit view model builds a fresh detail page after saving and pushes it with
  `PagesToRemove = isNewObject ? 1 : 2`, which assumes the stack is exactly
  `list → edit` or `list → detail → edit`;
- the OData and EF view models repeat the same flow.

Transitions are then duplicated once per adapter, depend on page counts instead of on what was
actually opened, and cannot be customised per entity without overriding persistence classes.

## Decision

- **EntityFlow core owns every transition** through `IEntityFlowNavigator`:
  open list, open detail, open edit, create, complete edit, select (navigate-for-result).
- **The navigator tracks flows, not page counts.** Every page pushed by the navigator is tagged
  with the flow it belongs to (attached property). Completing an edit removes exactly the pages
  of that flow (edit, and the detail of the same entity it was opened from), regardless of what else is on the stack.
- **Providers decide custom workflows.** `EntityWorkflowProvider<TEntity>` creates the pages and
  can override transitions, e.g. `ResolveAfterSave(...)` returning *show detail*, *go back* or
  *a custom page*. *Go back* closes only the edit page. "Custom workflow" means overriding these resolutions, not subclassing view models.
- **Adapters implement data access only**:
  - `IEntityStore<TEntity>`: `QueryAsync(EntityQuery)` for paged/sorted/filtered lists,
    `BeginEditAsync(IEditContext)` for an edit session, and reload of a single entity.
  - `IEntityEditSession<TEntity>`: the entity under edit, `IsNew`, `SaveAsync`, `DiscardAsync`.
    XPO maps it to a `UnitOfWork`, EF to a `DbContext` from `IDbContextFactory`, OData to a
    change-tracked DTO sent with POST/PATCH.
  - `EntityQuery` carries search text, sort key, filter object, prefilter code, skip and take.
    Each adapter translates it; `IQueryable`-based helpers are shared by XPO and EF.
- **Base view models move to core and are optional.** `EntityListViewModel<T>`,
  `EntityDetailViewModel<T>` and `EntityEditViewModel<T>` are written once against
  `IEntityStore<T>`. Apps may implement the contracts from [0005](0005-small-viewmodel-contracts.md)
  directly instead.

## Consequences

- Adapters shrink from full view-model hierarchies to a store and a session per technology.
- Saving no longer corrupts the stack when an edit is opened from an unexpected place, for
  example from a search result or a deep link.
- A fake in-memory store makes the whole workflow testable without a database.
- `EntityQuery` is a lowest common denominator. Adapter-specific querying (XPO criteria,
  EF `Include`) is reached through adapter-specific extension points on the store, not through
  core.
