# 0008. Dialogs, popups and wait forms leave the navigation service

- Status: Accepted
- Date: 2026-11-22

## Context

A navigation service easily grows to mix page navigation with:

- popup navigation through Mopups (`PushPopupAsync`, `PopPopupAsync`, `PopAllPopupAsync`, with a
  separate `IsNavigatingPopup` guard),
- a wait form (`ShowWaitForm`, `HideWaitForm`),
- error presentation (`ShowError`), which the static `NavigationService` extensions call
  automatically on any exception during a push.

Every consumer of navigation then depends on Mopups and on one idea of how errors look.

## Decision

- `Honu.Maui.Navigation` covers page navigation only: push, pop, modal, navigate-for-result,
  remove pages, tab selection.
- Popups and the wait form go to an optional `Honu.Maui.Popups` package on CommunityToolkit.Maui.
  Its popup is an ordinary MAUI modal page with a transparent background, is maintained and needs
  no platform setup. Mopups was the other candidate; its last release targets .NET 8.
- The app calls `UseMauiCommunityToolkit` itself, next to `UseMauiApp`. The toolkit's analyzer comes
  with the package and looks for the call in that method; without it the app does not compile
  (`MCT001`). `UseHonuPopups` could make the call only if the package suppressed that error in every
  app.
- A dialog returns its result through `IAcceptsNavigationResult<T>`, the same contract as a page, so a
  view model does not know whether it is on a page or in a dialog.
- The `IWaitForm` contract is in Core, so EntityFlow does not depend on the toolkit. EntityFlow saves
  under the wait form whenever one is registered; an app or one edit view model turns it off with
  `ShowWaitFormOnSave`.
- EntityFlow asks its own questions, the sort chooser and the discard-changes confirmation, through
  `IEntityFlowDialogService`. The default uses the MAUI action sheet and alert on the current page and
  can be replaced.
- A popup does not count as leaving the page. MAUI raises `Disappearing` on the page below, but Core
  recognises a modal page presented over the full screen and keeps the lifecycle, the toolbar and
  `CurrentPage` as they were. Core does not reference the toolkit for that.
- Error presentation is not a library concern. Exceptions propagate to the caller. EntityFlow
  passes them to `IEntityFlowErrorHandler` when the app registers one; without it they propagate.

## Consequences

- Navigation has no third-party dependency beyond MAUI.
- Apps choose their own popup library.
- Exceptions during a push are not swallowed, so apps have to handle them.
