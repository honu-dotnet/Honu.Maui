# Architecture Decision Records

Decisions behind the Honu MAUI family (Wizard, Toolbar, Navigation, EntityFlow and its
persistence adapters). Each record states the context, the decision and its consequences.
Records stay **Proposed** until code proves them. All current records are
accepted and implemented (see the milestones in [../layout.md](../layout.md#milestones)).

| # | Title | Status |
| --- | --- | --- |
| [0001](0001-record-architecture-decisions.md) | Record architecture decisions | Accepted |
| [0002](0002-split-packages-by-dependency.md) | Split packages by dependency, not by layer | Accepted |
| [0003](0003-navigation-interceptor-pipeline.md) | Navigation extends through an interceptor pipeline, not inheritance | Accepted |
| [0004](0004-toolbar-independent-of-viewmodel.md) | Toolbar does not require a base view model | Accepted |
| [0005](0005-small-viewmodel-contracts.md) | Small view-model contracts instead of a fat `IViewModel` | Accepted |
| [0006](0006-dependency-injection-over-service-locator.md) | Dependency injection over static service locators | Accepted |
| [0007](0007-no-app-infrastructure-in-core.md) | No app infrastructure in the core packages | Accepted |
| [0008](0008-dialogs-out-of-navigation.md) | Dialogs, popups and wait forms leave the navigation service | Accepted |
| [0009](0009-edit-context-typing.md) | Edit context typing | Accepted |
| [0010](0010-monorepo-versioning-namespaces.md) | Monorepo, lockstep versioning, namespaces and xmlns | Accepted |
| [0012](0012-navigation-hosts-navigationpage-and-shell.md) | Two navigation hosts: NavigationPage and Shell | Accepted |
| [0013](0013-workflow-in-core-adapters-provide-data.md) | Workflow transitions live in EntityFlow core; adapters provide data only | Accepted |
| [0014](0014-stable-names-and-defaults.md) | Stable names and defaults | Accepted |
| [0015](0015-query-options-over-the-store-query-type.md) | Query options generic over the store's query type; OData bound to its client's builder | Accepted |
| [0016](0016-entityflow-page-controls.md) | EntityFlow ships page controls; lists refresh when they reappear | Accepted |
| [0017](0017-offline-entity-cache.md) | Offline copies of opened entities in an encrypted LRU cache on disk | Accepted |

The package layout, type inventory and milestones that follow from these records are in
[../layout.md](../layout.md).

## Implementation order

1. **Honu.Maui.Toolbar** ([0004](0004-toolbar-independent-of-viewmodel.md)) - smallest, standalone,
   immediately useful.
2. **Honu.Maui.Navigation** ([0003](0003-navigation-interceptor-pipeline.md),
   [0008](0008-dialogs-out-of-navigation.md), [0012](0012-navigation-hosts-navigationpage-and-shell.md))
   - shared core first, then `NavigationPageHost` and `ShellHost` against one scenario suite:
   `NavigateForResultAsync`, `PagesToRemove`, `TabbedPage` tab selection, double-tap protection,
   guarded back.
3. **Honu.Maui.EntityFlow** ([0005](0005-small-viewmodel-contracts.md),
   [0009](0009-edit-context-typing.md)) - built only on the two packages above.
4. Persistence adapters (`.Xpo`, `.OData`, `.EntityFrameworkCore`).

## Template

```markdown
# NNNN. Title

- Status: Proposed | Accepted | Superseded by NNNN | Rejected
- Date: YYYY-MM-DD

## Context
What forces are at play, what is the problem.

## Decision
What we do.

## Consequences
What becomes easier, what becomes harder, what we give up.
```
