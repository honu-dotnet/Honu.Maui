# 0016. EntityFlow ships page controls; lists refresh when they reappear

- Status: Accepted
- Date: 2026-12-06

## Context

EntityFlow provided view models but no views. Every list page therefore repeated the same XAML:
search bar, record count, busy indicator, `RefreshView`, `CollectionView` bound to `Items`,
`ItemThreshold` and `ItemThresholdReached`. It also needed code-behind for item taps,
multi-selection in select mode and the search bar (the samples carried a `ListPageBehavior` for
this). Details repeated caption and value label pairs. Phone numbers, email addresses, links and
related entities had no tap behaviour at all.

Lists also have to reload when they appear again: without that, a list does not show what was
just saved.

The controls are views. EntityFlow itself should stay usable without them, for apps with their own
list design. A separate package would buy nothing for that: the controls need nothing beyond
EntityFlow and MAUI ([0002](0002-split-packages-by-dependency.md)), and unused controls
cost an app nothing but a few kilobytes.

## Decision

- The controls live in `Honu.Maui.EntityFlow`, in the `Controls/` folder and the
  `Honu.Maui.EntityFlow.Controls` namespace, mapped to the shared
  `http://schemas.slachta.eu/honu/maui` xmlns ([0010](0010-monorepo-versioning-namespaces.md)).
  The view models do not depend on them. They are:
  - `EntityListView` (a `ContentView`) and `EntityListPage` (a `ContentPage` hosting it, with the
    title bound to `PageTitle`). They bind the list view model's members by name, because the entity
    type is unknown to the control. Taps go to `IEntityListViewModel.SelectionChanged`, and select mode
    syncs `IEntityListViewModel.SelectedItems`. The busy indicator stays outside the list
    (an Android footer issue). No empty view is shown while the first page loads.
  - `DetailItem` (a caption and a value) and `ClickableDetailItem` (the value is an `InteractiveLabel`).
  - `InteractiveLabel` with `TapAction` `ShowDetail`, `Phone`, `Email` or `Uri`. `Command` takes
    priority over `TapAction`. When the device cannot dial, send email or open the link,
    the label offers to copy the text instead of failing. Platform calls go through
    `IEntityFlowLauncher`, which defaults to MAUI Essentials and can be replaced in DI. Errors go to
    `IEntityFlowErrorHandler`, or are logged; a tap never crashes the app.
- Changes to the rest of EntityFlow that the controls need:
  - `IEntityListViewModel` gains `SelectedItems`, `SelectionChanged` and `SearchCommand`;
    `EntityListViewModel` implements them explicitly over its typed members.
  - `IEntityFlowNavigator.OpenDetailAsync(IModelEntity)` opens a detail when the type is known
    only at run time. It looks up the provider by the runtime type, then its base types (ORM proxies).
  - `EntityFlowTexts` gains the texts of the copy offer.
- `ListRequest.RefreshOnReappearing` (default true) reloads the list when it appears
  again. It is skipped when the list was already reloaded while hidden, for example by a filter
  applied on the filter page. The behaviour lives in `EntityListViewModel`, so it works with or
  without the controls.

## Consequences

- A list page is an item template; a detail page is a column of `DetailItem`s. The samples lost
  their `ListPageBehavior` and the list boilerplate.
- Lists show saved changes without app code. The cost is a reload of the first page on every
  return, and the scroll position resets. Lists where that matters set `RefreshOnReappearing = false`.
- Binding the view model by name means a renamed member breaks the list only at run time. The names
  are part of `EntityListViewModel`'s public API and are covered by the controls' tests.
- Apps that keep their own list views are unaffected, apart from the refresh default.
  Breaking (before the first preview): implementers of `IEntityListViewModel` or
  `IEntityFlowNavigator` outside the library must add the new members.
