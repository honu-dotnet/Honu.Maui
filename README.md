# Honu.Maui

[![CI][ci-badge]][ci] [![.NET 11][dotnet-badge]][dotnet] [![License: MIT][license-badge]][license] [![NuGet][nuget-badge]][nuget] [![Downloads][downloads-badge]][nuget]

**Lists, details and edit forms for .NET MAUI business apps, without writing them again for every entity.**

You describe the entity and its pages. Honu.Maui adds search, sorting, filters, paging, navigation, saving and
the question about unsaved changes.

![Customer list, customer detail and an edit page that is saving][screenshots]

## Quick look

Three pages and their view models, wired together:

```csharp
public sealed class ProductProvider(IServiceProvider services)
    : EntityWorkflowProvider<Product>(services)
{
    public override Page CreateListPage(ListRequest request)
        => CreatePage<ProductListPage, ProductListViewModel>(request);

    public override Page CreateDetailPage(Product entity)
        => CreatePage<ProductDetailPage, ProductDetailViewModel>(entity);

    public override Page CreateEditPage(EditContext<Product> context)
        => CreatePage<ProductEditPage, ProductEditViewModel>(context);
}
```

The data, here from EF Core:

```csharp
builder
    .UseHonuNavigation()
    .UseHonuEntityFlow(options => options.AddProvider<ProductProvider>());

builder.Services.AddEntityFrameworkEntityStore<AppDbContext, Product>(o => o
    .AddSort("name", "Name", q => q.OrderBy(p => p.Name))
    .UseSearch((q, text) => q.Where(p => p.Name.Contains(text))));
```

And from any page:

```csharp
await navigator.OpenListAsync<Product>();
```

[Getting started][getting-started] goes through the whole example, entity and pages included.

## Packages

Take only what you need. Navigation, the toolbar and the wizard work without entities.

| Package | What you get |
| --- | --- |
| `Honu.Maui.Core` | [Navigation][wiki-navigation] with results and back guards, for `NavigationPage` and Shell. A [toolbar][wiki-toolbar] that follows the view model. A [wizard][wiki-wizard] |
| `Honu.Maui.Popups` | [Dialogs that return a value and a wait form][wiki-popups] |
| `Honu.Maui.EntityFlow` | [List, detail and edit][wiki-entityflow] of your entities, with ready [controls][wiki-controls] |
| `Honu.Maui.EntityFlow.EntityFrameworkCore` | Data from [Entity Framework Core][wiki-stores] |
| `Honu.Maui.EntityFlow.Xpo` | Data from [DevExpress XPO][wiki-stores] |
| `Honu.Maui.EntityFlow.OData` | Data from an [OData service][wiki-stores], with an [offline cache][wiki-offline] |

In XAML, all of them share one prefix: `xmlns:honu="http://schemas.slachta.eu/honu/maui"`.

## Status

Preview; the packages are on [nuget.org][nuget] as `1.0.0-preview.1`. The sample runs on Android and Windows.
iOS has not been tried yet; reports from anyone who runs it are welcome in [Discussions][discussions].

Only `Honu.Maui.Core` supports trimming and NativeAOT.

Honu has its own version numbers, starting at 1.0. All packages share one version. A new major version means that
your app may need changes.

## Try the sample

Customers, orders and products, plus a menu with every feature on its own page. It needs the .NET 11 SDK with the MAUI
workload:

```bash
dotnet build samples/Honu.Maui.Sample -f net11.0-android -t:Run
```

It uses Shell. `samples/Honu.Maui.NavigationPageSample` is a small app on `NavigationPage`: one list of contacts with
detail and edit.

## Learn more

- [Wiki][wiki]: every feature with short examples
- [Versions and compatibility][wiki-versions]: what to watch for on Android 16
- [Adding an entity with an AI agent][add-entity]: instructions to copy into your repository
- [Design decisions][adr] and [package layout][layout]

Released under the [MIT license][license].

[ci]: https://github.com/honu-dotnet/Honu.Maui/actions/workflows/ci.yml
[ci-badge]: https://github.com/honu-dotnet/Honu.Maui/actions/workflows/ci.yml/badge.svg?branch=main
[dotnet]: https://dotnet.microsoft.com/apps/maui
[dotnet-badge]: https://img.shields.io/badge/.NET%20MAUI-11-512BD4
[license]: https://github.com/honu-dotnet/Honu.Maui/blob/main/LICENSE
[license-badge]: https://img.shields.io/badge/license-MIT-2A7B76
[screenshots]: https://raw.githubusercontent.com/honu-dotnet/Honu.Maui/main/docs/images/screenshots.png
[getting-started]: https://github.com/honu-dotnet/Honu.Maui/wiki/Getting-Started
[wiki]: https://github.com/honu-dotnet/Honu.Maui/wiki
[wiki-navigation]: https://github.com/honu-dotnet/Honu.Maui/wiki/Navigation
[wiki-toolbar]: https://github.com/honu-dotnet/Honu.Maui/wiki/Toolbar
[wiki-wizard]: https://github.com/honu-dotnet/Honu.Maui/wiki/Wizard
[wiki-popups]: https://github.com/honu-dotnet/Honu.Maui/wiki/Popups
[wiki-entityflow]: https://github.com/honu-dotnet/Honu.Maui/wiki/EntityFlow
[wiki-controls]: https://github.com/honu-dotnet/Honu.Maui/wiki/Controls
[wiki-stores]: https://github.com/honu-dotnet/Honu.Maui/wiki/Stores
[wiki-offline]: https://github.com/honu-dotnet/Honu.Maui/wiki/Offline-Cache
[wiki-versions]: https://github.com/honu-dotnet/Honu.Maui/wiki/Versions-And-Compatibility
[add-entity]: https://github.com/honu-dotnet/Honu.Maui/blob/main/docs/ai/add-entity.md
[adr]: https://github.com/honu-dotnet/Honu.Maui/blob/main/docs/adr/README.md
[layout]: https://github.com/honu-dotnet/Honu.Maui/blob/main/docs/layout.md
[discussions]: https://github.com/honu-dotnet/Honu.Starter/discussions

[nuget]: https://www.nuget.org/packages/Honu.Maui.Core/
[nuget-badge]: https://img.shields.io/nuget/vpre/Honu.Maui.Core.svg
[downloads-badge]: https://img.shields.io/nuget/dt/Honu.Maui.Core.svg
