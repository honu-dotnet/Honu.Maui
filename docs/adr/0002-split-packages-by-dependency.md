# 0002. Split packages by dependency, not by layer

- Status: Accepted
- Date: 2026-11-22

## Context

A common way to split a framework is by layer: abstractions → core → implementation → one
package per persistence technology, plus utility packages (infinite scrolling, controls, platform
tools, logging, constants).

Layering does not keep concerns apart. The core layer tends to collect navigation, toolbar, async
commands, caching, converters, barcode scanning, SkiaSharp, logging, popups and CommunityToolkit,
so anything that needs navigation pulls in a barcode scanner. Meanwhile the parts that really need
to cooperate - the workflow, the navigation service and the toolbar - get joined by inheritance
and type checks (see
[0003](0003-navigation-interceptor-pipeline.md), [0004](0004-toolbar-independent-of-viewmodel.md)),
so separating them into packages would not by itself let them be combined freely.

Splitting the other way, one package per feature, is not free either. Features that need nothing
but MAUI gain nothing from separate packages: an app saves a few kilobytes but has to find,
reference and keep in step more packages. XAML users never see the split, because every package
maps to one `honu:` xmlns ([0010](0010-monorepo-versioning-namespaces.md)).

## Decision

A package boundary follows a dependency. Features with the same dependencies share a package;
inside it, each feature has its own folder and namespace, and features are joined only through
the points where one plugs into another, not by inheritance or type checks.

| Package | Contents | Depends on |
| --- | --- | --- |
| `Honu.Maui.Core` | Navigation: push/pop, navigate-for-result, page lifecycle bridging, interceptor pipeline. Toolbar: item definitions, evaluators, reactive manager. Wizard: multi-step wizard control. The `IWaitForm` contract, so that EntityFlow can use a wait form without depending on Popups | MAUI |
| `Honu.Maui.EntityFlow` | `IModelEntity`, workflow providers, registry, List/Detail/Edit contracts and view models, workflow interceptor, page controls ([0016](0016-entityflow-page-controls.md)) | Core, CommunityToolkit.Mvvm |
| `Honu.Maui.EntityFlow.Xpo` | XPO data adapter | EntityFlow, DevExpress.Xpo |
| `Honu.Maui.EntityFlow.OData` | OData data adapter | EntityFlow, PanoramicData.OData.Client |
| `Honu.Maui.EntityFlow.EntityFrameworkCore` | EF Core data adapter | EntityFlow, EF Core |
| `Honu.Maui.Popups` (optional) | Dialog with a result, wait form ([0008](0008-dialogs-out-of-navigation.md)) | Core, CommunityToolkit.Maui |

**Rule for Core:** Core references nothing but MAUI. A feature that needs a third-party package
(CommunityToolkit, SkiaSharp, a barcode scanner, …) does not go into Core; it gets its own
package.

The toolbar does not know about navigation, and navigation knows about the toolbar in one place only:
after a Shell route navigation (`GoToAsync`), Shell has created and shown the page itself, so the
navigation service tells the toolbar that the page has already appeared. Otherwise the
navigation service does not attach the toolbar in its page lifecycle handling or add
result-confirmation items itself; the toolbar hooks the page itself
([0004](0004-toolbar-independent-of-viewmodel.md)) and the result-confirmation button is
contributed by whoever needs it, through the pipeline ([0003](0003-navigation-interceptor-pipeline.md)).

Converters, barcode scanning and platform tools are out of scope for now. Each can be added later
if there is demand: to Core when it needs nothing but MAUI, otherwise as its own package.

## Consequences

- An app needs one package (`Honu.Maui.Core`, or `Honu.Maui.EntityFlow`, which brings Core) plus
  at most one adapter.
- An app that wants only the toolbar also gets the navigation service and the wizard. All are
  small and have no dependency beyond MAUI.
- EntityFlow's adapters keep heavy third-party dependencies (DevExpress, OData, EF) out of
  everyone else's dependency graph.
- The rule for Core has to be enforced in review: its project file references only MAUI.
