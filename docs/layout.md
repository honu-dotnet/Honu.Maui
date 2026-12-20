# Honu.Maui - package layout, type inventory and roadmap

Derived from the records in [adr/](adr/README.md). Names are the intended public API; signatures
are indicative and may change during implementation, but any change of *responsibility* needs an
ADR.

## Repository layout

```
Honu.Maui/
  Honu.Maui.slnx
  Directory.Build.props                  LangVersion, Nullable, ImplicitUsings, CI detection
  .github/workflows/                     build.yml (shared: build, test, pack), ci.yml (pushes, pull requests, v* tags),
                                         publish.yml (snapshot by hand)
  targets/                               versioning targets (exist)
  docs/adr/                              decision records
  docs/layout.md                         this file
  src/
    Directory.Build.props                settings and NuGet metadata common to the packages
    Directory.Packages.props             central package versions for src/
    Honu.Maui.Core/                      MAUI-only features, one folder each: Navigation/, Toolbar/, Wizard/;
                                         Pages/ holds what they share, Popups/ the wait form contract
    Honu.Maui.Popups/                    dialog with a result and wait form
    Honu.Maui.EntityFlow/                workflow; Controls/ holds the page controls
    Honu.Maui.EntityFlow.Xpo/
    Honu.Maui.EntityFlow.EntityFrameworkCore/
    Honu.Maui.EntityFlow.OData/
  tests/
    Shared/                              dispatcher stubs, FakeNavigationHost; linked into the test projects
    Honu.Maui.Core.Tests/                Toolbar/ and Wizard/ headless with the shared DispatcherStub;
                                         Navigation/ against FakeNavigationHost
    Honu.Maui.Popups.Tests/              popups in a headless app
    Honu.Maui.EntityFlow.Tests/          workflow against an in-memory store
    Honu.Maui.EntityFlow.Adapters.Tests/ EF store on EF InMemory, OData query translation and offline cache
    Honu.Maui.DeviceTests/               host scenarios, run under both hosts (not yet)
  samples/                               in Honu.Maui.slnx
    Honu.Maui.Sample/                    Shell app: domain, stores, pages and use cases (one IUseCase class each)
    Honu.Maui.NavigationPageSample/      NavigationPage app for testing the other host: one in-memory entity, one workflow
```

Every library targets `net11.0`, `UseMaui=true`, one C# namespace per feature
([0010](adr/0010-monorepo-versioning-namespaces.md), [0002](adr/0002-split-packages-by-dependency.md)),
and maps each of them to the shared
`http://schemas.slachta.eu/honu/maui` xmlns when it has XAML-visible types. `Use…` registration
extensions live in `Microsoft.Maui.Hosting`. Only Core sets `IsAotCompatible`.

## Dependency graph

```
Honu.Maui.Core                           → Microsoft.Maui.Controls (nothing else, ADR 0002; Navigation, Toolbar, Wizard)
Honu.Maui.Popups                         → Honu.Maui.Core, CommunityToolkit.Maui
Honu.Maui.EntityFlow                     → Honu.Maui.Core, CommunityToolkit.Mvvm
Honu.Maui.EntityFlow.Xpo                 → Honu.Maui.EntityFlow, DevExpress.Xpo
Honu.Maui.EntityFlow.EntityFrameworkCore → Honu.Maui.EntityFlow, Microsoft.EntityFrameworkCore
Honu.Maui.EntityFlow.OData               → Honu.Maui.EntityFlow, PanoramicData.OData.Client
```

All packages need `Microsoft.Maui.Controls` 11.0.20 or newer. `System.Security.Cryptography.Pkcs` is pinned in the XPO
adapter because `DevExpress.Xpo` pulls a vulnerable version.

## Type inventory

### Honu.Maui.Core / Toolbar - namespace `Honu.Maui.Toolbar`

| Type | Kind | Responsibility |
| --- | --- | --- |
| `PageToolbarExtensions` | static | `page.CreateToolbarItem(string identifier)`, `page.RemoveToolbarItem(id)`, `page.GetToolbarDefinitions()`, `page.RefreshToolbarAsync()` |
| `ToolbarItemBuilder` | class | fluent: `UseText`, `UseIcon`, `UseIconEvaluator<TContext>`, `UseVisibilityEvaluator<TContext>(Func<TContext,bool>)`, `UseCommand(ICommand)`, `UseCommand<TContext>(Func<TContext,Task>)`, `UsePriority`, `UseOrder`, `UseAutomationId`, `UseBinding(property, Func<BindingBase>)` (compiled binding) or by path, `Register()` |
| `ToolbarItemDefinition` | sealed class | identifier, text, icon, evaluators, command, order, priority, automation id, bindings |
| `IToolbarRefreshTrigger` | interface | optional on binding context: `event EventHandler? ToolbarRefreshRequested` |
| `PageToolbarStore` | internal | definitions per page (`ConditionalWeakTable<Page,…>`) |
| `ToolbarController` | internal | per page: hooks Appearing/Disappearing/BindingContextChanged/PropertyChanged, rebuilds only the Honu-created items in `Page.ToolbarItems`, serialised by a gate; icons assigned after 16 ms as clones (Android workaround) |
| `ToolbarHostingExtensions` | static | `UseHonuToolbar()` |

`Register()` replaces an existing definition with the same identifier.

### Honu.Maui.Core / Navigation - namespace `Honu.Maui.Navigation`

| Type | Kind | Responsibility |
| --- | --- | --- |
| `INavigationService` | interface | `PushAsync(Page, NavigationOptions?)`, `PushForResultAsync<T>(Page, NavigationOptions?)`, `PopAsync`, `PushModalAsync`, `PopModalAsync`, `RemovePages(IEnumerable<Page>)`, `PrepareRootPageAsync(Page)`, `IsNavigating`, `CurrentPage`, `NavigationStack` (pushed pages only; Shell's `null` root entry is left out) |
| `IShellNavigationService` | interface | `: INavigationService` + `GoToAsync(string route, IDictionary<string,object>?)` |
| `NavigationOptions` | sealed record | `Animate`, `SelectedTabIndex`, `ReplaceTopCount`, `ReplacePages`; `UseAnimate`, `UseTabIndex`, `UsePagesToRemove`, `UseReplacePages` |
| `NavigationResult<T>` | readonly struct | `IsConfirmed`, `Value` - distinguishes "cancelled" from `default(T)` |
| `INavigationResultHandle<T>` | interface | `CompleteAsync(T value)` (completes and pops), `CancelAsync()` |
| `IAcceptsNavigationResult<T>` | interface | on binding context: `void SetResultHandle(INavigationResultHandle<T>)` |
| `IPageNavigationInterceptor` | interface | `Order`, `OnBeforePushAsync`, `OnAfterPushAsync` ([0003](adr/0003-navigation-interceptor-pipeline.md)) |
| `NavigationContext` | sealed class | `Navigation`, `Options`, `IsForResult`, `Items` |
| `IPageLifecycleAware` | interface | optional on binding context: `OnAppearingAsync`, `OnAppearedAsync`, `OnDisappearingAsync`, `OnLoadedAsync`, `OnUnloadedAsync`, `OnDestroyedAsync` |
| `IBackNavigationGuard` | interface | `ValueTask<bool> CanLeaveAsync()` ([0012](adr/0012-navigation-hosts-navigationpage-and-shell.md)) |
| `INavigationHost` | interface | current `INavigation`, push/pop/remove, `AttachBackGuard(Page, Func<ValueTask<bool>>)`, `SuppressBackGuards()` |
| `NavigationService` | sealed class | shared core: pipeline, double-push guard (ignore, not queue), result tracking, replace pages, lifecycle bridging (Appearing → yield → Appeared; Destroyed once the page left both stacks) |
| `NavigationPageHost` / `HonuNavigationPage` | sealed class / class | host for `NavigationPage` apps; custom back button on guarded pages, hardware back via `HonuNavigationPage` |
| `ShellHost` | sealed class | host for Shell apps, `Shell.Navigating` + deferral, routes |
| `HonuNavigationOptions` | class | `UseNavigationPage()`, `UseShell()`, `AddInterceptor<T>()`, back-button options |
| `NavigationHostingExtensions` | static | `UseHonuNavigation(Action<HonuNavigationOptions>)` |

### Honu.Maui.Core / Wizard - namespace `Honu.Maui.Wizard`

Moved in from the former [Honu.Maui.Wizard](https://github.com/jslachta/Honu.Maui.Wizard)
repository (last release there: 10.1.2); public API unchanged except the hosting class.

| Type | Kind | Responsibility |
| --- | --- | --- |
| `WizardControl` | class (XAML, `Grid`) | step host with title and Back / Next / Finish buttons; `Steps`, `CurrentStepIndex` (indexes `Steps` in full, skipped steps included), `CurrentStep`, `GoNextAsync`, `GoBackAsync`, `GoToStepAsync(int / string)`, button texts and visibility, `NavigatingCommand`, `FinishCommand`, events `Navigating`, `StepChanged`, `Finished` |
| `WizardFrame` | class (`Grid`) | holds the step views, animated transitions (`TransitionDuration`), `ForwardAsync`, `BackwardAsync`, `GoToAsync` |
| `WizardStep` | class (`ContentView`) | optional step wrapper: `StepId`, `Title`, `IsSkipped` (stepped over, never removed, so indexes stay stable) |
| `WizardNavigatingEventArgs` | class (`CancelEventArgs`) | `NavigatingFrom`, `NavigatingTo`, `Direction`, `GetDeferral()` for async validation |
| `WizardDeferral` | sealed class | `Complete()` / `Dispose()` releases the pending navigation |
| `StepChangedEventArgs` | class | `PreviousStep`, `CurrentStep` |
| `WizardStepInfo` | sealed class | `Index`, `Step`, `StepId` |
| `WizardNavigationDirection` | enum | direction of a navigation |
| `WizardHostingExtensions` | static | `UseHonuWizard()`, a no-op integration point (was `Microsoft.Maui.Controls.Hosting.AppBuilderExtensions` in the old package) |

### Honu.Maui.Core / Pages - namespace `Honu.Maui.Pages`

| Type | Kind | Responsibility |
| --- | --- | --- |
| `OverlayPage` | internal static | recognises a popup: a modal page presented over the full screen |
| `PageVisibility` | internal | Appearing and Disappearing of a page without those caused by a popup; used by the navigation lifecycle and the toolbar |

### Honu.Maui.Core / Popups - namespace `Honu.Maui.Popups`

| Type | Kind | Responsibility |
| --- | --- | --- |
| `IWaitForm` | interface | `RunAsync(message, work)`, `RunAsync<T>(message, work)`; shown after a delay, always closed with the work. In Core, so that EntityFlow can use it without the toolkit; implemented by `Honu.Maui.Popups` |

### Honu.Maui.Popups - namespace `Honu.Maui.Popups`

| Type | Kind | Responsibility |
| --- | --- | --- |
| `IDialogService` | interface | `ShowForResultAsync<T>(View, IPopupOptions?)` → `NavigationResult<T>`; the binding context is `IAcceptsNavigationResult<T>`, as on a page |
| `HonuPopupsOptions` | class | wait form: `WaitFormDelay` (300 ms), `WaitFormView` |
| `PopupsHostingExtensions` | static | `UseHonuPopups(Action<HonuPopupsOptions>)` |

### Honu.Maui.EntityFlow - namespace `Honu.Maui.EntityFlow`

Member names and defaults of the base view models are fixed by
[0014](adr/0014-stable-names-and-defaults.md) (`Items`, `ItemThreshold`,
`LoadItems`, `ItemThresholdReached`, `ReloadListViewCommand`, `SelectionChanged`, `OnSaveCommand`,
`OnBeforeSave`, `ValidateModel`, `OnSaving`, `OnCustomSaving`, `OnSaved`, `OnCustomSaved`, ...).

**Model and providers**

| Type | Kind | Responsibility |
| --- | --- | --- |
| `IModelEntity` | interface | `bool IsNewObject`; `INotifyPropertyChanged` optional |
| `IIntIdentifiedObject` | interface | `int Id`; default OData key |
| `IEditContext` / `EditContext<TEntity>` | interface / sealed class | `Model`, `IsNew`, `EntityType` ([0009](adr/0009-edit-context-typing.md)) |
| `ListRequest` | sealed record | `ListViewId`, `PreFilterCode`, `HasFilterActionEnabled`, `PageTitle`, `CanNavigateToDetail`, `IsAddButtonVisible`, `IsSelectMode`, `AllowMultipleSelection`, `RefreshOnReappearing`, `CustomData` |
| `IEntityWorkflowProvider` | interface | untyped: `EntityType`, `CreateListPage(ListRequest)`, `CreateDetailPage(IModelEntity)`, `CreateEditPage(IEditContext)`, `CreateFilterPage(IEntityListViewModel)`, `CanOpenDetail(IModelEntity)` |
| `IEntityWorkflowProvider<TEntity>` | interface | typed counterpart + `CreateEditContext(TEntity?)`, `ResolveAfterSave(EntitySavedContext<TEntity>)` |
| `EntityWorkflowProvider<TEntity>` | abstract class | bridges typed ↔ untyped, defaults (no filter page, detail allowed, show detail after save); optional `IServiceProvider` constructor and `CreatePage<TPage, TViewModel>(args)` (`ActivatorUtilities`: services from the container, runtime arguments by type) |
| `AfterSaveAction` | sealed class | `ShowDetail`, `GoBack`, `Show(Page)` |
| `EntitySavedContext<TEntity>` | sealed class | entity, `WasNew`, source `IEditContext` |
| `IEntityWorkflowRegistry` / `EntityWorkflowRegistry` | interface / sealed class | provider lookup; duplicate registration throws; fallback `UnsupportedWorkflowProvider` |

**Workflow**

| Type | Kind | Responsibility |
| --- | --- | --- |
| `EntityFlowContract` / `EntityFlowContractOptions` / `EntityFlowContractReport` | static class / options / report | `Verify(IServiceProvider, …)`: provider per entity (`RequireProvidersFor(assembly)`, `Ignore<T>`), transient store, unique sort keys, list/select/detail/edit/filter pages bound to the right view models; `ThrowIfInvalid()` |
| `IEntityFlowNavigator` / `EntityFlowNavigator` | interface / sealed class | `CreateRootListPageAsync<T>`, `CreateRootListPage<T>` (synchronous, for `ShellContent.Content` in a Shell constructor), `OpenListAsync<T>`, `OpenDetailAsync<T>`, `OpenDetailAsync(IModelEntity)` (runtime type, for controls), `OpenEditAsync<T>`, `CreateAsync<T>`, `CompleteEditAsync<T>`, `SelectAsync<T>` → `NavigationResult<IReadOnlyList<T>>`, `SelectOneAsync<T>` → `NavigationResult<T>`, `CreateFilterPage<T>`, `OpenFilterAsync` ([0013](adr/0013-workflow-in-core-adapters-provide-data.md)) |
| `EntityFlowPage` | static | attached `FlowId` per pushed page |
| `EntityFlowToolbarInterceptor` | internal sealed | Filter (2000000001) and Sort (2000000000) on lists, optional Add, Confirm (2100000000) in select mode; Edit on details; Save on edits |
| `IEntityFlowDialogService` | interface | sort chooser and discard-changes question; default uses MAUI `DisplayActionSheetAsync` / `DisplayAlertAsync` ([0008](adr/0008-dialogs-out-of-navigation.md)) |
| `EntityFlowContext` | sealed class | navigator, navigation, dialogs, filter store, options, logger factory, error handler, wait form for VM constructors ([0006](adr/0006-dependency-injection-over-service-locator.md)) |
| `EntityFlowOptions` / `EntityFlowTexts` / `EntityFlowToolbarItemOptions` | classes | `AddProvider<T>()`, `PageSize` (15), `ConfirmDiscardChanges`, `ShowWaitFormOnSave`, `AddToolbarItemEnabled`, `FilterStoreScope`, texts, toolbar texts/icons/automation ids ([0007](adr/0007-no-app-infrastructure-in-core.md)) |
| `IEntityFlowErrorHandler` | interface | optional app hook; without it errors propagate ([0008](adr/0008-dialogs-out-of-navigation.md)) |
| `EntityFlowHostingExtensions` | static | `UseHonuEntityFlow(Action<EntityFlowOptions>)`, `AddHonuEntityFlow(IServiceCollection, …)` |

**View-model contracts** ([0005](adr/0005-small-viewmodel-contracts.md))

| Type | Members |
| --- | --- |
| `IEntityListViewModel` | `ListViewId`, `PageTitle`, `IsSelectMode`, `AllowMultipleSelection`, `IsFilterEnabled`, `HasFilter`, `FilterCommand`, `IsSortEnabled`, `SortCommand`, `IsAddButtonVisible`, `AddCommand`, `ReloadListViewCommand`, `ConfirmSelectionCommand`, `OnFilterChangedAsync` |
| `IEntityDetailViewModel` | `IsEditable`, `EditCommand`, `Entity` |
| `IEntityEditViewModel` | `IsEditable`, `IsChangedRecord`, `SaveCommand` (`IAsyncRelayCommand`); inherits `IBackNavigationGuard` |
| `IEntityFilterViewModel` | `ListViewModel`, `HasFilter`, `FilterObject`, `ApplyFilterCommand`, `CancelFilterCommand`, `EnsureLoadedAsync` |
| `IFilterObject` | marker for filter state |

**Data contracts** ([0013](adr/0013-workflow-in-core-adapters-provide-data.md))

| Type | Members |
| --- | --- |
| `IEntityStore<TEntity>` | `SortOptions`, `QueryAsync(EntityQuery)` → `EntityPage<TEntity>`, `BeginEditAsync(IEditContext)`, `ReloadAsync(TEntity)`; transient, disposed with the view model |
| `IEntityEditSession<TEntity>` | `Entity`, `IsNew`, `SaveAsync`, `DiscardAsync`; `IAsyncDisposable` |
| `EntityQuery` | `SearchText`, `SortKey`, `Filter`, `PreFilterCode`, `Skip`, `Take` |
| `EntityPage<TEntity>` | `Items`, `HasMore`, `TotalCount` |
| `SortOption` | `Key`, `DisplayName`; the first option is the default |
| `EntityQueryOptions<TEntity,TQuery,TSelf>` / `QueryableQueryOptions<TEntity,TSelf>` | `AddSort`, `UseSearch`, `UseFilter`, `AddPreFilter`, `ApplyFilters`, `ApplySort` over the store's query type ([0015](adr/0015-query-options-over-the-store-query-type.md)); the `IQueryable<T>` variant adds `Apply` (with paging) and is the base of the XPO and EF options; OData uses `ODataQueryBuilder<T>` |
| `IListFilterStore` / `InMemoryListFilterStore` | JSON per key `ListViewId_FilterType[_scope]` |

**Optional base view models** (on CommunityToolkit.Mvvm `ObservableObject`)

| Type | Responsibility |
| --- | --- |
| `EntityViewModelBase` | lifecycle: first `Appearing` initialises, `ShouldReInitializeOnAppearing`, init hooks, `LifeTimeCts`, error routing |
| `EntityListViewModel<TEntity>` | infinite scroll (`PageSize` 15), search, sort chooser, filter, add, select mode with `ConfirmSelectionCommand`, reload on reappearing (`ListRequest.RefreshOnReappearing`) |
| `EntityDetailViewModel<TEntity>` | own session per view model, `EditCommand` |
| `EntityEditViewModel<TEntity>` | session lifetime, `ChangedProperties` / `IsChangedRecord`, `GetModelEditableState`, save pipeline ending in `navigator.CompleteEditAsync`, discard question as back guard |
| `EntityFilterViewModel<TEntity,TFilter>` | `FilterInstance` edited on a clone of `OriginalFilter`, stored as JSON, apply/cancel reload the list |

### Honu.Maui.EntityFlow / Controls - namespace `Honu.Maui.EntityFlow.Controls` ([0016](adr/0016-entityflow-page-controls.md))

| Type | Responsibility |
| --- | --- |
| `EntityListPage`, `EntityListView` | list page / view over `EntityListViewModel<T>`: search, count, busy indicator, pull-to-refresh, infinite scroll, tap to detail, select mode; app supplies `ItemTemplate` |
| `DetailItem`, `ClickableDetailItem` | caption and value on a detail page; clickable value is an `InteractiveLabel` |
| `InteractiveLabel` | `TapAction` `ShowDetail` / `Phone` / `Email` / `Uri` or `Command`; offers to copy when the device cannot act |
| `IEntityFlowLauncher` | open / dial / copy, default over MAUI Essentials, replaceable in DI |

### Adapters

| Package / namespace | Types | Notes |
| --- | --- | --- |
| `Honu.Maui.EntityFlow.Xpo` | `XpoEntityStore<TEntity>`, `XpoEditSession<TEntity>`, `XpoQueryOptions<TEntity>`, `UseHonuEntityFlowXpo(Func<UnitOfWork>)`, `AddXpoEntityStore<TEntity>(…)`, also keyed | list `UnitOfWork` recreated on reload; `UnitOfWork` per edit session; replaces static `WorkflowUoWFactory` |
| `Honu.Maui.EntityFlow.EntityFrameworkCore` | `EntityFrameworkEntityStore<TContext,TEntity>`, `EntityFrameworkEditSession<TContext,TEntity>`, `EntityFrameworkQueryOptions<TEntity>`, `UseHonuEntityFlowEntityFramework<TContext>()`, `AddEntityFrameworkEntityStore<TContext,TEntity>(…)`, also keyed | `IDbContextFactory<TContext>`; no-tracking lists; context per edit session |
| `Honu.Maui.EntityFlow.OData` | `ODataEntityStore<TEntity>`, `ODataEditSession<TEntity>`, `ODataQueryOptions<TEntity>`, `UseHonuEntityFlowOData(Func<IServiceProvider, ODataClient>)`, `AddODataEntityStore<TEntity>(…)`, also keyed | PanoramicData `ODataClient`; options over `ODataQueryBuilder<T>` (typed `Filter`/`OrderBy`, values encoded by the client; raw strings as shortcuts), filters joined with `and`; key from `IIntIdentifiedObject` or `UseKey`; POST new / PATCH whole entity, then re-read; connectivity check |

## Milestones

| # | Scope | Status |
| --- | --- | --- |
| M0 | Skeleton | done |
| M1 | Toolbar | done, headless tests |
| M2 | Navigation core | done, tests against fake host |
| M3 | `NavigationPageHost`, `ShellHost` | done; both hosts verified on an Android 16 emulator through the two samples (back guard on the bar button, the Android back button and gesture); the sample runs on Windows; iOS not run, device-test suite not done |
| M4 | EntityFlow contracts, registry, navigator, toolbar interceptor | done, in-memory workflow tests |
| M5 | Base view models | done, save pipeline, back guard, select and filter covered by tests |
| M6 | EF adapter | done, tests on EF InMemory |
| M7 | XPO adapter | implemented; tests on an XPO in-memory data store not done |
| M8 | OData adapter (PanoramicData) | implemented; query translation tested, no stub OData service yet |
| M9 | Sample (Shell) and device tests | sample done and verified on Android; device tests not done |
| - | First preview `1.0.0-preview.1` (tag `v1.0.0-preview.1`) | after M9 |

## Resolved questions

1. `IModelEntity` does not require `INotifyPropertyChanged`; the edit view model uses it for
   `ChangedProperties` when present.
2. `INavigableObject` (empty marker) is dropped.
3. Select mode returns entities (`NavigationResult<IReadOnlyList<T>>`); `IIntIdentifiedObject` is the
   default key where one is needed (OData).
4. OData client: `PanoramicData.OData.Client`.
5. EntityFlow ships its view models and its page controls in one package (namespace
   `Honu.Maui.EntityFlow.Controls`); see [0016](adr/0016-entityflow-page-controls.md) and
   [0002](adr/0002-split-packages-by-dependency.md).
