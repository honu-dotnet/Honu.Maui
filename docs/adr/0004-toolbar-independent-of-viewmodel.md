# 0004. Toolbar does not require a base view model

- Status: Accepted
- Date: 2026-11-22

## Context

A reactive toolbar is useful: items are declared once with evaluators for visibility and icon,
and are rebuilt when the view model changes. Built the obvious way, it couples to the rest of the
framework:

- Definitions are stored **in the view model**, so registration fails unless the binding context
  implements lifecycle and definition-storage interfaces.
- Evaluators are typed against an umbrella `IViewModel`, which also drags in navigation-result
  members ([0005](0005-small-viewmodel-contracts.md)).
- Attaching and detaching the reactive manager happens inside the navigation service, so the
  toolbar only works for pages pushed through that service.

The toolbar can then be used only with one base view model and one navigation service.

## Decision

`Honu.Maui.Toolbar` stands on its own:

- Definitions are stored **with the page** (`ConditionalWeakTable<Page, …>`), not in the view model.
  No interface is required of the binding context. The state stays in the view model and the page only
  describes how to show it, so a page can be created again for the same view model: it registers its
  items in the constructor or through an interceptor and gets the same toolbar.
- Evaluators are generic over any binding context type:
  `UseVisibilityEvaluator<TContext>(Func<TContext, bool>)`, `UseIconEvaluator<TContext>(…)`.
  When the binding context is not a `TContext`, the item is hidden, and an icon evaluator gives way to
  the item's default icon.
- Re-evaluation is triggered by `INotifyPropertyChanged` on the binding context when it is
  available, and by `BindingContextChanged`. A binding context may also implement the optional
  `IToolbarRefreshTrigger` to ask for a refresh when no property has changed.
- The toolbar hooks the page itself: it builds the items on `Appearing` and removes them on
  `Disappearing`.
- Items are declared with a fluent builder:
  `page.CreateToolbarItem(identifier).UseText(…).UsePriority(…).UseCommand(…).Register()`.

## Consequences

- Works with any MVVM approach (CommunityToolkit.Mvvm, plain `INotifyPropertyChanged`, none),
  with or without Honu navigation.
- EntityFlow registers its List/Detail/Edit toolbar items through a navigation interceptor
  ([0003](0003-navigation-interceptor-pipeline.md)) using the same public API as any app.
- View models cannot enumerate "their" toolbar definitions; the page can, with
  `page.GetToolbarDefinitions()`.
- While the page is visible, every `PropertyChanged` rebuilds the toolbar, even when the property has
  nothing to do with it. Nobody has to list the properties an item depends on, at the price of extra
  work.
