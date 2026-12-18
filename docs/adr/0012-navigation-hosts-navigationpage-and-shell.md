# 0012. Two navigation hosts: NavigationPage and Shell

- Status: Accepted
- Date: 2026-11-22

## Context

Honu must work in apps built with `NavigationPage` and in apps built with Shell. Wizard already
does, but it is a single `View`. Navigation is different: the two models disagree on how pages
are created, how stacks are organised and whether going back can be cancelled.

| Concern | NavigationPage | Shell |
| --- | --- | --- |
| Push a page instance | `INavigation.PushAsync(page)` | `Shell.Current.Navigation.PushAsync(page)`, which pushes onto the current `ShellSection` stack |
| Route / URI navigation | none | `GoToAsync("route?id=1")`, `Routing.RegisterRoute`, DI-created pages |
| Remove pages under the top | `RemovePage` | `RemovePage`, or relative routes (`../..`) |
| Tabs | `TabbedPage`, where each tab may host its own `NavigationPage` | `TabBar`/`Tab`, each `ShellSection` has its own stack |
| Modal | `PushModalAsync` | `PushModalAsync`, or `Shell.PresentationMode` |
| **Cancel back navigation** (dirty edit form) | no cancelable event. Android and Windows: every back source, the button in the bar included, calls `OnBackButtonPressed` of the `NavigationPage`. iOS: calls only `OnBackButtonPressed` of the page itself | `Shell.Navigating` with `Cancel()` and `GetDeferral()`, covering all back sources |
| Back button customisation | `NavigationPage.SetHasBackButton` | `Shell.BackButtonBehavior` |
| Page left / destroyed | `NavigatedFrom`, `Disappearing`, `Unloaded` | the same events |

Most of the behaviour EntityFlow needs works the same way in both: push an instance, push for a
result, remove pages, modal, lifecycle, toolbar, double-tap guard. Real asymmetries appear only
in **cancelable back**, **routes/deep links** and **tab stacks**.

## Decision

- **One contract, one shared core, two thin hosts.**
  - `INavigationService` is the only contract apps and EntityFlow use.
  - The shared core owns everything host-independent: the interceptor pipeline
    ([0003](0003-navigation-interceptor-pipeline.md)), the double-push guard, navigate-for-result
    bookkeeping, page replacement, lifecycle bridging and back-navigation guards.
  - A host adapter (`INavigationHost`) supplies the current `INavigation`, performs
    the push, pop and remove, and reports back-navigation attempts. Two implementations:
    `NavigationPageHost` and `ShellHost`, registered with `UseHonuNavigation(o => o.UseShell())`
    or `o.UseNavigationPage()`, which is the default.
- **Instance navigation is primary in both hosts.** Workflow providers return `Page` instances,
  and `ShellHost` pushes them through `Shell.Current.Navigation`. EntityFlow therefore behaves
  identically under both hosts without any routes.
- **Routes are a Shell-only extra.** `ShellHost` may additionally offer `GoToAsync(route,
  parameters)`, and interceptors run for route navigations too (on the resolved page). Nothing in
  EntityFlow depends on routes.
- **Navigate-for-result ends on navigation events, not on view-model lifecycle.** The result is
  `Cancelled` when the page leaves the stack without confirming one; Honu checks the stack after its own
  pops and when the page is unloaded. This works the same under both hosts and
  for every back source: toolbar back, hardware back, swipe and programmatic pop.
- **Cancelable back is an explicit, documented capability.**
  - Contract: `IBackNavigationGuard`, typically implemented by an edit view model, with
    `ValueTask<bool> CanLeaveAsync()`.
  - `ShellHost` enforces it for every back source through `Shell.Navigating` and a deferral.
  - `NavigationPageHost` enforces it through `HonuNavigationPage`, which the app uses instead of
    `NavigationPage`. It covers the standard button in the bar on Android and Windows and the Android
    back button and gesture. With a plain `NavigationPage` nothing is guarded there.
  - iOS does not ask the `NavigationPage`, so there Honu replaces the back button of guarded pages with
    its own (`ReplaceBackButtonOnGuardedPages`). The swipe-back gesture is not guarded.
  - iOS has not been tried on a device. MAUI 11 calls `OnBackButtonPressed` of the page for both the
    button and the gesture, so a page could ask the guard itself and keep the standard button. This
    waits for somebody who can test it.
- **Tabs.** Both hosts navigate within the stack of the currently selected tab.
  `NavigationOptions.SelectedTabIndex` keeps its meaning for a pushed `TabbedPage`. Switching
  top-level Shell tabs is not part of `INavigationService`.
- **Testing.** The shared core is unit-tested against a
  fake host without an app. Each host has a sample app to go through by hand:
  `Honu.Maui.Sample` runs on Shell, the small `Honu.Maui.NavigationPageSample` on `NavigationPage`.
  Automated device tests with the same scenarios for both hosts are planned, not written.

## Consequences

- EntityFlow and app code do not know which host is used, except through capabilities that are
  documented as host-specific (routes).
- Behaviour is **the same where MAUI allows it, and documented where it does not**: under
  `NavigationPage` on iOS, guarding the back button means Honu draws its own, which looks different
  from the platform default.
- The host adapters stay small, so the risk of two diverging implementations is contained to
  roughly push/pop/remove and back interception.
- Headless unit tests alone cannot verify the hosts. Until there are device tests, a change of a host
  has to be tried in both samples.
- Mixing hosts in one app (a `NavigationPage` inside a Shell modal, for example) is unsupported
  until a real use case appears.
