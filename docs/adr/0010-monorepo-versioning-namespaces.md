# 0010. Monorepo, lockstep versioning, namespaces and xmlns

- Status: Accepted
- Date: 2026-11-22

## Context

`Honu.Maui.Wizard` started in its own repository. It puts every public type in one namespace
(`Honu.Maui.Wizard`) and registers a family-wide XAML namespace
`http://schemas.slachta.eu/honu/maui`. Its versioning policy: the major version tracks MAUI
(10.x for MAUI 10), so breaking changes land on minor releases.

Toolbar, Navigation, EntityFlow and the adapters change together - an interceptor contract
change touches three packages at once.

## Decision

- **Repository.** Navigation, Toolbar, Wizard, EntityFlow and the persistence adapters live in one
  repository (`Honu.Maui`), one solution, one CI pipeline. The Wizard is the `Wizard/` folder of
  `Honu.Maui.Core` ([0002](0002-split-packages-by-dependency.md)); the separate
  `Honu.Maui.Wizard` package and repository are no longer developed.
- **Versioning.** All packages in the monorepo share one version and release together, numbered
  from 1.0 independently of MAUI. Adapters ship with the same version even when unchanged.
  - Major: an upgrade known to need changes in the app, such as a removed or changed API, or a new major
    version of .NET and MAUI. A new version of XPO, EF Core, the OData client or the toolkit does not raise it
    by itself.
  - Minor: every other regular release.
  - Patch: a fix of a released version.

  The MAUI version a release needs is in its package dependencies and in the wiki, not in its number.
- **Previews and releases.** The tag is the version: `v1.0.0-preview.1` gives `1.0.0-preview.1` and `v1.0.0`
  gives the stable `1.0.0`. Commits after a tag give snapshots, `1.0.0-preview.1.N` after the preview and
  `1.0.1-dev.N` after the stable release. Honu.OData uses the same rules; they are in
  `targets/version.targets`.
- **C# namespaces.** One namespace per feature (`Honu.Maui.Navigation`, `Honu.Maui.Toolbar`,
  `Honu.Maui.Wizard`, `Honu.Maui.EntityFlow`, `Honu.Maui.EntityFlow.Controls`,
  `Honu.Maui.EntityFlow.Xpo`, …), not per package: a package may hold several features
  ([0002](0002-split-packages-by-dependency.md)). Folders inside a feature do not add
  namespace segments. This keeps the Wizard rule "one `using` per feature".
- **XAML.** Every package maps each namespace with XAML-visible types to the shared
  `http://schemas.slachta.eu/honu/maui` xmlns via `XmlnsDefinition`, so apps keep one `honu:`
  prefix. Type names must therefore be unique across the family.
- **Registration.** Each feature offers `Use…` on `MauiAppBuilder`
  ([0006](0006-dependency-injection-over-service-locator.md)), placed in the
  `Microsoft.Maui.Hosting` namespace.
- **Target framework.** `net11.0` only until a package needs platform-specific code. Honu supports one
  MAUI version at a time: MAUI 10 is supported until May 2027 only, and the newer CommunityToolkit.Maui
  and OData client do not target `net10.0`.

## Consequences

- Cross-package refactoring is one pull request.
- Consumers never have to find a compatible combination of Honu package versions.
- Unchanged packages get version bumps they do not strictly need.
- The number does not tell which MAUI version a package is for; a reader has to look it up.
- Nobody reviews every change for compatibility, so a minor release may still break something by mistake.
  After the first release, package validation of the .NET SDK can compare the API with the previous one.
- The shared xmlns requires a naming check across packages when adding XAML-visible types.
- Apps that used the standalone `Honu.Maui.Wizard` package switch to `Honu.Maui.Core`; their
  `using Honu.Maui.Wizard` and `honu:` XAML stay as they are. The standalone package was
  numbered by older rules; its last release is 10.1.2, and the tag `v11.0.0` in its repository only
  opened the 11.x line.
