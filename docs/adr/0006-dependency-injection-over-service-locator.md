# 0006. Dependency injection over static service locators

- Status: Accepted
- Date: 2026-11-22

## Context

Frameworks often reach services through statics backed by a platform service provider:

- `NavigationService.Current` and extension methods on `INavigation` (`navigation.PushAsync(page)`)
  that silently resolve the service and swallow exceptions into `ShowError`.
- `WorkflowProviderRegistry.Current`, cached in a static field the first time it is read, and
  throwing if its registration method was not called.

Statics hide dependencies, make tests share global state, and the cached registry cannot be
replaced once read.

## Decision

- All services are registered in `MauiAppBuilder.Services` and injected through constructors:
  `INavigationService`, `IEntityWorkflowRegistry`, interceptors, options.
- Registration happens through `Use…` extension methods per package
  (`UseHonuToolbar()`, `UseHonuNavigation()`, `UseHonuEntityFlow(o => o.AddProvider<…>())`).
  Workflow providers are registered as DI services and may themselves take dependencies.
  `UseHonuToolbar()` registers nothing today and calling it is optional; it is kept so that apps which call
  it need no change if the toolbar ever needs a service.
- No static `Current` in the libraries. The one exception to constructor injection are the EntityFlow
  controls: XAML creates them, so they take services from their handler or from the running application.
  This is internal to the controls.
- Extension methods on `INavigation` that resolve services implicitly are not carried over.
- Navigation errors propagate to the caller; the library does not decide how to present them
  ([0008](0008-dialogs-out-of-navigation.md)). EntityFlow passes errors of loading and saving to the app's
  `IEntityFlowErrorHandler`, or rethrows them when there is none. Errors in page
  lifecycle callbacks are only logged, nobody awaits those.

## Consequences

- Testable without a running app: the registry, the pipeline and providers can be constructed
  directly in unit tests (as the Wizard tests already do for the control).
- Call sites are slightly more verbose than `navigation.PushAsync(page)`.
- Providers become ordinary DI services instead of instances passed to `params` at startup.
- A provider must not take `EntityFlowContext` or `IEntityFlowNavigator` in its constructor: those need the
  registry, which needs the providers. It takes `IServiceProvider` and resolves them when it creates a page;
  `CreatePage` of the base provider does so.
