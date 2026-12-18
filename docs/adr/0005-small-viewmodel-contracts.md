# 0005. Small view-model contracts instead of a fat `IViewModel`

- Status: Accepted
- Date: 2026-11-22

## Context

A common root contract is

```csharp
public interface IViewModel :
    INotifyPropertyChanged,
    IToolbarDefinitionStorage,
    IPageLifecycleViewModel,
    INavigationResultViewModel { }
```

with the list, detail and edit contracts all deriving from it. Every view model in the workflow
then has to carry toolbar storage, seven lifecycle events,
a `CancellationTokenSource`, a `TaskCompletionSource` for navigation results and a confirm
command - which in practice means it has to derive from one base view model.

A detail contract that returns `Page` from `GetEditPage()` also makes view models create views.

## Decision

- Drop the umbrella `IViewModel`. Each package defines only what it actually calls:
  - Navigation: `IAcceptsNavigationResult<T>` for navigate-for-result, `IBackNavigationGuard` for a page
    that asks before leaving, and the optional `IPageLifecycleAware` for lifecycle callbacks.
  - Toolbar: nothing required ([0004](0004-toolbar-independent-of-viewmodel.md)).
  - EntityFlow: `IEntityListViewModel`, `IEntityDetailViewModel`, `IEntityEditViewModel` and
    `IEntityFilterViewModel`, each containing only the members the toolbar, the navigator and the list
    control read (e.g. `IsEditable`, `EditCommand`, `SaveCommand`, `IsFilterEnabled`, `IsBusy`).
- View models do not create pages. Moving from detail to edit goes through the workflow provider
  (`CreateEditPage`), which owns page creation.
- EntityFlow ships base view models (`EntityListViewModel<T>`, `EntityDetailViewModel<T>`,
  `EntityEditViewModel<T>`) as a convenience. Nothing requires them: the workflow, the toolbar, the list
  control and `EntityFlowContract` accept any view model that implements the contract.

## Consequences

- An app can implement the EntityFlow contracts on its own view models, including ones built on
  CommunityToolkit.Mvvm `ObservableObject`.
- More, smaller interfaces to document.
- A view model without the base class does its own loading, paging and saving. The list control binds `Items`,
  `ItemThreshold` and `ItemThresholdReached` by name; they are not part of the contract.

## Implementation notes (2026-12-05)

- The optional lifecycle interface is `IPageLifecycleAware` in Honu.Maui.Navigation, with six
  callbacks (`OnAppearingAsync`, `OnAppearedAsync`, `OnDisappearingAsync`, `OnLoadedAsync`,
  `OnUnloadedAsync`, `OnDestroyedAsync`). It replaces the planned `INavigationAware`.
- The base view model lifecycle lives in the optional `EntityViewModelBase` in EntityFlow core.
