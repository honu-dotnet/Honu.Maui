# 0009. Edit context typing

- Status: Accepted
- Date: 2026-11-22

## Context

A provider with an untyped method `Page GetEditView(EditContext<IModelEntity> model)` usually
forwards it in a typed base class like this:

```csharp
public virtual Page GetEditView(EditContext<IModelEntity> modelEditContext)
{
    if (modelEditContext is EditContext<TModel> typed) return GetEditView(typed);
    throw new InvalidOperationException(...);
}
```

`EditContext<T>` is a class, and generic classes are not covariant, so an
`EditContext<IModelEntity>` is never an `EditContext<TModel>`. The untyped path always throws.

A registry that stores providers as `object` and casts them to the abstract base class has a related
weakness: a provider implementing only the interface fails at runtime.

## Decision

- Introduce a non-generic `IEditContext` (`IModelEntity? Model`, `bool IsNew`,
  `Type EntityType`) implemented by `EditContext<TModel>`. The untyped provider method
  `CreateEditPage(IEditContext)` is implemented by the typed base class, which casts `Model`, not the context.
- A context for a new entity may carry a template in `Model`. Stores create an empty entity and do not read
  the template: only the app knows which values may be copied (not keys, not XPO associations), so the edit
  view model copies them.
- A context without a model that is not for a new entity is refused by the constructor.
- The registry stores `IEntityWorkflowProvider` and exposes a typed accessor over an
  `IEntityWorkflowProvider<TModel>` interface, not over the abstract base class.
- `IModelEntity` is the only constraint on entities; there is no empty marker interface next to it.

## Consequences

- Untyped code can create an edit page through the provider. `IEntityFlowNavigator` opens only details
  without knowing the type; an untyped `OpenEditAsync` can be added when somebody needs it.
- Providers can be written without deriving from the base class.
- An entity of another type passed through the untyped method is found at runtime only.
