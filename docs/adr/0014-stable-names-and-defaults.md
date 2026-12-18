# 0014. Stable names and defaults

- Status: Accepted
- Date: 2026-12-05

## Context

The list, detail and edit view models have a set of public names and defaults that apps build on.
Every renamed member or changed default is a migration cost for those apps, so they are fixed here.

## Decision

- Public names of EntityFlow, unless another record decides otherwise:
  `Items`, `ItemThreshold`, `IsReloading`, `LoadItems`, `ItemThresholdReached`,
  `ReloadListViewCommand`, `SelectionChanged`, `SearchCommand`, `SortCommand`, `FilterCommand`,
  `AddCommand`, `ListViewId`, `PreFilterCode`, `ModelInstance`, `ChangedProperties`,
  `IsChangedRecord`, `IsModelEditable`, `GetModelEditableState`, and the save pipeline
  `OnSaveCommand` → `OnBeforeSave` → `ValidateModel` → `OnSaving` (`OnCustomSaving`) → `OnSaved`
  (`OnCustomSaved`).
- Defaults: page size 15, the first sort option is the default, list/detail/edit do not
  re-initialise on every `Appearing`, one data session per view model, toolbar priorities
  Filter 2000000001, Sort/Edit/Save 2000000000, Confirm 2100000000.
- Changing a name or a default needs a new record.

## Consequences

- Apps can rely on these names and defaults across releases.
- Some names read oddly in new code (`SelectionChanged` is a command, `OnSaved` navigates).
  They stay; new members follow normal .NET naming.
