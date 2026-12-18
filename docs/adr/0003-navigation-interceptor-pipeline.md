# 0003. Navigation extends through an interceptor pipeline, not inheritance

- Status: Accepted
- Date: 2026-11-22

## Context

A workflow can add behaviour to navigation by subclassing:

```csharp
public class WorkflowNavigationService : NavigationServiceBase
{
    public override Action<Page>? OnBeforePushPageAction => page =>
    {
        if (page.BindingContext is IDetailViewModel) page.RegisterDetailViewToolbarItems();
        if (page.BindingContext is IEditViewModel)   page.RegisterEditViewToolbarItems();
        if (page.BindingContext is IListViewModel)   page.RegisterListViewFilterToolbarItem();
    };
}
```

Such a base service typically does the same internally when navigating for a result, adding the Confirm
toolbar item, and callers can pass yet another `beforePushAction` delegate, which is chained
with `+=`.

Only one subclass can win. A second feature that needs to touch pages before they are pushed
(authorization, analytics, a different workflow) has to subclass `WorkflowNavigationService`,
and two such features cannot be combined.

## Decision

`Honu.Maui.Navigation` exposes a pipeline of interceptors resolved from DI:

```csharp
public interface IPageNavigationInterceptor
{
    /// Lower runs first.
    int Order => 0;

    ValueTask OnBeforePushAsync(Page page, NavigationContext context);
    ValueTask OnAfterPushAsync(Page page, NavigationContext context) => ValueTask.CompletedTask;
}

public sealed class NavigationContext
{
    public INavigation Navigation { get; }
    public NavigationOptions Options { get; }
    public bool IsForResult { get; }
    public IDictionary<string, object?> Items { get; }   // per-push scratch space
}
```

- `NavigationService` is `sealed`. It runs every registered
  `IPageNavigationInterceptor` in `Order` before and after each push.
- Features register interceptors:
  `services.AddSingleton<IPageNavigationInterceptor, EntityFlowToolbarInterceptor>()`; an app uses
  `UseHonuNavigation(o => o.AddInterceptor<T>())`.
- There is no per-call hook: the caller creates the page, so it can prepare the page before pushing it.
- Pages that are not pushed get the interceptors too. The first page of the app and the root pages of
  tabs go through `PrepareRootPageAsync`. A page opened by a Shell route (`GoToAsync`) is created by
  Shell, so its interceptors run right after it has appeared.
- The core navigation behaviour is covered by tests before anything else is built on it:
  `IsNavigating` double-push guard, page replacement (`ReplaceTopCount`, `ReplacePages`),
  `SelectedTabIndex` for `TabbedPage`,
  `PushForResultAsync` completing with `Cancelled` when the page is removed without a result.
- The navigation service adds no Confirm button. EntityFlow's interceptor adds it to lists, where it
  shows while several items can be selected. `PushForResultAsync` sets `NavigationContext.IsForResult`
  for interceptors of apps that need to tell such a push apart.

## Consequences

- EntityFlow needs no navigation subclass.
- Any number of features can cooperate on the same push, in a defined order.
- The interceptor is async, unlike an `Action<Page>` hook, so preparation can await
  (e.g. load permissions) without fire-and-forget. A slow one delays the page, and other pushes are
  ignored meanwhile.
- Interceptor order becomes a public contract that has to be documented per package.
- The pipeline belongs to the shared navigation core. It runs identically under both navigation
  hosts, NavigationPage and Shell ([0012](0012-navigation-hosts-navigationpage-and-shell.md)).
