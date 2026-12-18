# 0007. No app infrastructure in the core packages

- Status: Accepted
- Date: 2026-11-22

## Context

Workflow code easily ends up depending on infrastructure that belongs to one app:

- an icon font (`FontAwesomeSymbols`, font families, a toolbar icon factory) for toolbar icons,
  which assumes the app bundles that font;
- a localizer for captions (`"Workflow.Save"` looked up in the app's resources);
- a constants class with UI-test automation ids;
- a framework-specific async command type in public contracts (`SaveCommand`,
  `ConfirmSelectionCommand`).

## Decision

- Icons, captions and automation ids for every item a Honu package adds are configuration, with
  plain defaults:

  ```csharp
  builder.UseHonuEntityFlow(o =>
  {
      o.Save.Text = "Save";
      o.Save.Icon = new FontImageSource { Glyph = "", FontFamily = "FA" };
      o.Save.AutomationId = "Honu.EntityFlow.Save";
  });
  ```

  Texts of dialogs and of saving are in `o.Texts`. Texts of a control are its bindable properties
  (`EntityListView.SearchPlaceholder`, `OfflineText`, the wizard's `BackText`, …); an app changes
  them everywhere with a style. One id is fixed: `Honu.Navigation.Back` of the replacement back
  button, whose caption is configurable.
- Localization is the app's job: it sets the options from its own resources. No localization
  abstraction ships in the core. Exception messages are in English and Honu does not show them; the
  app decides what the user sees in `IEntityFlowErrorHandler`.
- Async commands in public contracts use `CommunityToolkit.Mvvm.Input.IAsyncRelayCommand`
  (or plain `ICommand` where awaiting is not needed). Honu does not ship its own command type.
- No font, image or other asset is bundled in the core packages.

## Consequences

- Core packages run in any app, without FontAwesome or any particular localization setup.
- CommunityToolkit.Mvvm becomes a dependency of the packages that expose async commands. It is
  small, widely used and has no MAUI-version coupling.
- Apps that want icons on the built-in toolbar items configure them once at startup.
