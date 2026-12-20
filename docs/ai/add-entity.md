# Adding an entity to a Honu.Maui.EntityFlow app

Instructions for an AI coding agent (also usable by people). Follow them to add a domain entity with
list, detail, edit and (optionally) filter pages to an app built on Honu.Maui.EntityFlow.

Copy this file into the app repository and point the agent at it, for example from `AGENTS.md` or
`CLAUDE.md`:

```markdown
To add or change a domain entity (list/detail/edit screens), follow docs/ai/add-entity.md.
```

Working examples of everything below are in `samples/Honu.Maui.Sample`: `Customers/` is the
plain case, `Orders/` has rules and a picker, `Products/` uses EF Core.

## Ownership: what you write and what you do not touch

The app owner keeps the core: navigation, workflow, toolbar, save pipeline, data-store setup,
styles. You write the domain: one set of files per entity, following the patterns below.

**You write, per entity:**

| File | Contents |
| --- | --- |
| `<Entity>.cs` | the entity (and `<Entity>Filter.cs` if the list has a filter) |
| `<Entity>ListViewModel.cs`, `<Entity>DetailViewModel.cs`, `<Entity>EditViewModel.cs` (`<Entity>FilterViewModel.cs`) | the view models |
| `<Entity>ListPage.xaml(.cs)`, `<Entity>DetailPage…`, `<Entity>EditPage…` (`<Entity>FilterPage…`) | the pages |
| `<Entity>WorkflowProvider.cs` | creates the pages |
| `<Entity>Store.cs` | store registration: an `Add<Entity>Store()` extension method with the sort, search and filter translation |
| two registration lines | `Add<Entity>Store()` and `AddProvider<<Entity>WorkflowProvider>()` in the app's hosting code |

Put them into one folder per entity (`Products/`), one type per file, in these subfolders. If the app
already groups its files differently, follow the app.

| Subfolder | Files |
| --- | --- |
| `Model/` | the entity, its filter, rules shared by the view models |
| `Data/` | the store registration, services, a `DbContext` |
| `ViewModels/` | the view models |
| `Views/` | the pages |
| `Workflow/` | the provider, helpers that open its pages |

**You do not:**

- push, pop or remove pages yourself (`Navigation.PushAsync`, `Shell.GoToAsync`, …). Move between
  screens only through `IEntityFlowNavigator` (`Navigator` in view models).
- add toolbar items for Add, Sort, Filter, Edit, Save or Confirm. EntityFlow adds them and binds
  their visibility to the view model.
- write save, discard or back-guard logic. The edit view model already saves through the store,
  asks before discarding changes and replaces the pages after a save.
- change Honu packages, `MauiProgram`, navigation host setup, the error handler or shared styles,
  unless the task says so.
- show error dialogs from view models. Throw, and the registered `IEntityFlowErrorHandler` shows them.

If the task cannot be done within these rules, stop and say what core change is needed instead of
working around it.

## Inputs to collect first

Before writing code, make sure you know:

1. **Entity name** and **fields** (name, type, required?).
2. **Data store**: EF Core, XPO, OData or in-memory, and whether the entity already exists there.
3. **List**: which fields to show, the sort options (first one is the default), what search
   matches, and whether there is a filter (and its fields).
4. **Rules**: validation, when an entity is read-only, what happens after save (default: show the
   detail).
5. **Entry point**: how the user reaches the list (Shell tab, button, picker from another entity).

Ask for anything missing that you cannot infer from existing entities in the app.

## Step 1: entity

The entity implements `IModelEntity`. Implement `IIntIdentifiedObject` when the key is an `int Id`
(needed by OData and in-memory stores; harmless elsewhere). Implement `INotifyPropertyChanged` (use
`ObservableObject`) so the edit page can track unsaved changes.

```csharp
using CommunityToolkit.Mvvm.ComponentModel;
using Honu.Maui.EntityFlow;

namespace MyApp;

public sealed partial class Product : ObservableObject, IModelEntity, IIntIdentifiedObject
{
    private int _id;
    private string _name = string.Empty;
    private decimal _price;

    public int Id { get => _id; set => SetProperty(ref _id, value); }

    public string Name { get => _name; set => SetProperty(ref _name, value); }

    public decimal Price { get => _price; set => SetProperty(ref _price, value); }

    public bool IsNewObject => Id == 0;
}
```

- `IsNewObject` must be true until the entity is saved. For XPO use `Session.IsNewObject(this)`; for
  EF and OData, compare the key with its default.
- If the store already has the entity class (EF model, XPO persistent class), add the interfaces to
  that class instead of creating a new one.
- A filter is a plain class implementing `IFilterObject`, with properties that serialise to JSON:

```csharp
public sealed class ProductFilter : IFilterObject
{
    public decimal? MaxPrice { get; set; }
}
```

## Step 2: store registration

Register a **transient** `IEntityStore<TEntity>`. Every view model gets its own store, which keeps
edit sessions separate. Sort keys are stable identifiers; display names are shown to the user.

Put the registration in `<Entity>Store.cs` as an extension method, so the hosting code stays a
list of entities (see `CustomerStore` in the samples). If the app already registers its stores
elsewhere, follow that. The examples below show only the method's body:

```csharp
public static class ProductStore
{
    public static IServiceCollection AddProductStore(this IServiceCollection services)
        => services.AddEntityFrameworkEntityStore<AppDbContext, Product>(o => o /* … */);
}
```

EF Core (`Honu.Maui.EntityFlow.EntityFrameworkCore`, after `UseHonuEntityFlowEntityFramework<TContext>()`):

```csharp
services.AddEntityFrameworkEntityStore<AppDbContext, Product>(o => o
    .AddSort("name", "Name", q => q.OrderBy(p => p.Name))
    .AddSort("price", "Price", q => q.OrderBy(p => p.Price).ThenBy(p => p.Name))
    .UseSearch((q, text) => q.Where(p => p.Name.Contains(text)))
    .UseFilter((q, f) => f is ProductFilter { MaxPrice: { } max } ? q.Where(p => p.Price <= max) : q));
```

XPO (`AddXpoEntityStore<TEntity>`) and OData (`AddODataEntityStore<TEntity>`) take the same methods.
For XPO the lambdas work on an `IQueryable<T>` as above. For OData they work on the client's query
builder, with typed `Filter`/`OrderBy`:

```csharp
services.AddODataEntityStore<Product>(o => o
    .UseEntitySet("Products")
    .AddSort("name", "Name", q => q.OrderBy(p => p.Name, false))
    .AddSort("price", "Price", q => q.OrderBy(p => p.Price, false).OrderBy(p => p.Name, false))
    .UseSearch((q, text) => q.Filter(p => p.Name.Contains(text)))
    .UseFilter((q, f) => f is ProductFilter { MaxPrice: { } max } ? q.Filter(p => p.Price <= max) : q));
```

The client encodes the values. Never build a raw `$filter` string from user input
(`$"contains(Name,'{text}')"`): an apostrophe breaks it and the user can change the query. Raw
strings (`.AddSort("name", "Name", "Name asc")`) are fine for fixed clauses.

**Several lists of one entity.** If a second list (for example a picker) only offers fewer sort
options, override `GetSortOptions()` in its view model. If it must search or sort differently,
register another store under a key. All three adapters have this overload:

```csharp
services.AddEntityFrameworkEntityStore<AppDbContext, Product>("picker", o => o
    .AddSort("code", "Code", q => q.OrderBy(p => p.Code))
    .UseSearch((q, text) => q.Where(p => p.Code.StartsWith(text))));
```

The list's view model asks for it, and the provider's `CreateListPage` chooses the page from the
request:

```csharp
public sealed class ProductPickerViewModel([FromKeyedServices("picker")] IEntityStore<Product> store, EntityFlowContext context, ListRequest? request)
    : EntityListViewModel<Product>(store, context, request);
```

- Keep the store without a key: detail and edit use it.
- A keyed store takes nothing over from the default one. For OData repeat `UseEntitySet`, `UseKey`
  and the offline settings, above all `UseOfflineCache(false)` for sensitive data.
- If both lists use the same filter class, give them different `ListRequest.ListViewId` values, otherwise they
  share the stored filter.
- The contract test checks keyed stores too, but opens only the default and select-mode lists. A
  mistyped key in another list shows up when that list is opened.

If the app has its own store implementation (the samples' `InMemoryEntityStore`, a REST client,
…), copy the registration of an existing entity and change only the entity-specific parts.

Keep expressions translatable by the store: no custom methods inside `Where`/`OrderBy` for EF, XPO
or OData.

## Step 3: view models

Derive from the EntityFlow base classes. Constructors take the store, the shared
`EntityFlowContext` and the per-page argument. Each class goes into its own file; the `using`s and the
namespace are shown only once here.

```csharp
using System.ComponentModel.DataAnnotations;
using Honu.Maui.EntityFlow;

namespace MyApp;

public sealed class ProductListViewModel(IEntityStore<Product> store, EntityFlowContext context, ListRequest? request)
    : EntityListViewModel<Product>(store, context, request)
{
    protected override string GetPageTitle() => IsSelectMode ? "Select product" : "Products";
}

public sealed class ProductDetailViewModel(IEntityStore<Product> store, EntityFlowContext context, Product entity)
    : EntityDetailViewModel<Product>(store, context, entity);

public sealed class ProductEditViewModel(IEntityStore<Product> store, EntityFlowContext context, EditContext<Product> editContext)
    : EntityEditViewModel<Product>(store, context, editContext)
{
    public string Title => EditContext.IsNew ? "New product" : "Edit product";

    public override void ValidateModel()
    {
        if (string.IsNullOrWhiteSpace(ModelInstance?.Name))
        {
            throw new ValidationException("Name is required.");
        }

        if (ModelInstance.Price < 0)
        {
            throw new ValidationException("Price cannot be negative.");
        }
    }
}

// Only when the list has a filter:
public sealed class ProductFilterViewModel(IEntityListViewModel list, EntityFlowContext context)
    : EntityFilterViewModel<Product, ProductFilter>(list, context);
```

Customise by overriding. Do not add parallel mechanisms. The hooks:

| Need | Override / member |
| --- | --- |
| list title | `EntityListViewModel.GetPageTitle()` |
| custom query (extra criteria from `Request.CustomData`) | `BuildQuery(skip, take)` |
| defaults for a new entity created from the list | `CreateEntityEditContext()` |
| tapping an item does something other than open the detail | `OnSelectionChanged(item)` |
| validation | `EntityEditViewModel.ValidateModel()`: throw `ValidationException` with a user-facing message |
| entity is read-only in edit (reason shown in `IsModelEditableReason`) | `GetModelEditableState()` |
| hide Edit on the detail | set `IsEditable = false` in `EntityDetailViewModel.OnInitializeFinished()` |
| derived fields before saving | `OnBeforeSave(args, entity)` |
| work after a save (on top of navigation) | `OnSaved(isNew, entity)`: call `base` |
| no wait form while saving (the saving navigates or shows its own progress) | `protected override bool ShowWaitFormOnSave => false`; for the whole app `EntityFlowOptions.ShowWaitFormOnSave` |
| extra data loading | `OnInitializeAsync(cancellationToken)` |
| filter defaults | `EntityFilterViewModel.InitializeFilter(filter)` |

Rules for view model code:

- Pick another entity with `await Navigator.SelectOneAsync<Customer>()`: tapping an item returns it.
  Check `result.IsConfirmed`, then copy the key and display fields from `result.Value`. See
  `OrderEditViewModel.SelectCustomerAsync` in the samples. To pick several, use `SelectAsync<Customer>()`:
  the user toggles items and taps Confirm, and `result.Value` is a list.
- Use `ConfigureAwait(true)` in view models (UI thread).
- Put domain rules shared by several view models in a small static class in `Model/` (see
  `OrderRules`), not in pages.

## Step 4: pages

XAML pages with compiled bindings (`x:DataType`). The constructor takes the view model and sets
`BindingContext`. No logic in code-behind.

**List page.** An `EntityListPage` (package Honu.Maui.EntityFlow, namespace `Honu.Maui.EntityFlow.Controls`, xmlns
`http://schemas.slachta.eu/honu/maui`). It brings the search bar, the record count, the busy
indicator, pull-to-refresh, infinite scrolling, tap to open the detail and multi-selection in select
mode, and binds the title to `PageTitle`. The page only supplies the item template:

```xml
<honu:EntityListPage xmlns="http://schemas.microsoft.com/dotnet/2021/maui"
                     xmlns:x="http://schemas.microsoft.com/winfx/2009/xaml"
                     xmlns:honu="http://schemas.slachta.eu/honu/maui"
                     xmlns:local="clr-namespace:MyApp"
                     x:Class="MyApp.ProductListPage"
                     EmptyView="No products">
    <honu:EntityListPage.ItemTemplate>
        <DataTemplate x:DataType="local:Product">
            <Grid Padding="16,10" ColumnDefinitions="*,Auto">
                <Label Text="{Binding Name}" FontAttributes="Bold" />
                <Label Grid.Column="1" Text="{Binding Price, StringFormat='{0:N2}'}" />
            </Grid>
        </DataTemplate>
    </honu:EntityListPage.ItemTemplate>
</honu:EntityListPage>
```

```csharp
using Honu.Maui.EntityFlow.Controls;

namespace MyApp;

public partial class ProductListPage : EntityListPage
{
    public ProductListPage(ProductListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
```

When the list must sit inside a larger page, put an `honu:EntityListView` (the same list as a view)
into a `ContentPage` instead. The list reloads when it appears again (back from a detail or an edit);
set `ListRequest.RefreshOnReappearing = false` to keep its items and scroll position.

**Detail page.** One `honu:DetailItem` per field, bound to `ModelInstance.<Field>`. The title is
usually the entity's name: `Title="{Binding ModelInstance.Name}"`. Use `honu:ClickableDetailItem`
for values the user acts on:

```xml
<VerticalStackLayout Padding="16,8">
    <honu:DetailItem Title="Name" Text="{Binding ModelInstance.Name}" />
    <honu:ClickableDetailItem Title="Phone" Text="{Binding ModelInstance.Phone}" TapAction="Phone" />
    <honu:ClickableDetailItem Title="Email" Text="{Binding ModelInstance.Email}" TapAction="Email" />
    <honu:ClickableDetailItem Title="Web" Text="{Binding ModelInstance.Web}" TapAction="Uri" />
    <!-- Opens the supplier's detail; the view model loads Supplier (see OrderDetailViewModel). -->
    <honu:ClickableDetailItem Title="Supplier" Text="{Binding ModelInstance.SupplierName}"
                              TapAction="ShowDetail" Entity="{Binding Supplier}" />
</VerticalStackLayout>
```

To load a related entity for `ShowDetail`, add its store to the detail view model's constructor
(`IEntityStore<Supplier> suppliers`, injected by `CreatePage`) and load it in `OnInitializeAsync`
after `base.OnInitializeAsync`. `InteractiveLabel` is the same tap behaviour as a plain label.

**Edit page.** Inputs bound two-way to `ModelInstance.<Field>`, each with
`IsEnabled="{Binding IsEditable}"`, plus:

```xml
<Label Text="{Binding IsModelEditableReason}" TextColor="DarkOrange" />
```

Do not add a busy indicator. In an app that calls `UseHonuPopups`, saving shows the wait form by itself. Only an
app without `Honu.Maui.Popups` binds an `ActivityIndicator` to `IsBusy`.

The title is `{Binding Title}`. A field that points to another entity is a label plus a "Select…"
button bound to a command that calls `Navigator.SelectOneAsync<T>` (see `OrderEditPage`).

**Filter page.** Inputs bound to `FilterInstance.<Field>` and two buttons: Apply
(`ApplyFilterCommand`) and Clear (`CancelFilterCommand`).

Use the app's existing styles (for example `FieldCaption`) instead of inline colours and fonts.

## Step 5: provider

One provider per entity. It only maps the workflow to pages. `CreatePage<TPage, TViewModel>(arg)`
builds the view model and then the page with dependency injection. The store (transient, so every
page gets its own), `EntityFlowContext` and any app service come from the container, the runtime
argument (request, entity, edit context, list view model) from `arg`. The page receives the view
model. Pages and view models need no registration.

```csharp
using Honu.Maui.EntityFlow;

namespace MyApp;

public sealed class ProductWorkflowProvider(IServiceProvider services) : EntityWorkflowProvider<Product>(services)
{
    public override Page CreateListPage(ListRequest request) => CreatePage<ProductListPage, ProductListViewModel>(request);

    public override Page CreateDetailPage(Product entity) => CreatePage<ProductDetailPage, ProductDetailViewModel>(entity);

    public override Page CreateEditPage(EditContext<Product> context) => CreatePage<ProductEditPage, ProductEditViewModel>(context);

    // Only with a filter:
    public override Page? CreateFilterPage(IEntityListViewModel listViewModel) => CreatePage<ProductFilterPage, ProductFilterViewModel>(listViewModel);
}
```

- To use an app service in a view model or page (for example a pricing service), add it as a
  constructor parameter and register it in the container. The provider does not change.
- Arguments are matched by type. Do not give a constructor two parameters of the same type that
  both come from `arg`, and never pass `null` as `arg`.
- If the app's existing providers build pages directly
  (`new ProductListPage(new ProductListViewModel(store, context, request))`), follow the existing
  style instead.

Workflow variations are overrides here, not navigation code elsewhere:

| Need | Override |
| --- | --- |
| after save, go back instead of showing the detail | `ResolveAfterSave(ctx) => AfterSaveAction.GoBack` (or depending on `ctx.WasNew`) |
| after save, show a custom page | `AfterSaveAction.Show(page)` |
| some items have no detail | `CanOpenDetail(entity)` |
| defaults for new entities from every entry point | `CreateEditContext(entity)` |

## Step 6: registration

Add the store and the provider next to the existing ones in the app's hosting code:

```csharp
builder.Services.AddCustomerStore();
builder.Services.AddProductStore();           // new

builder.UseHonuEntityFlow(options =>
{
    options.AddProvider<CustomerWorkflowProvider>();
    options.AddProvider<ProductWorkflowProvider>();   // new
});
```

## Step 7: entry point

Use one of these, depending on what the task asks for:

- Button or menu: `await navigator.OpenListAsync<Product>();`
- Shell tab: `new ShellContent { Title = "Products", Content = navigator.CreateRootListPage<Product>() }`
  in the `AppShell` constructor.
- Picker from another entity's edit page: `Navigator.SelectOneAsync<Product>(…)` (step 3).
- A prefiltered or restricted list: pass a `ListRequest` (`PreFilterCode`, `IsAddButtonVisible`,
  `HasFilterActionEnabled`, `CanNavigateToDetail`, `PageTitle`, `CustomData`).

## Step 8: verify

Build the app and run the **domain contract test** (see below). It must pass before anything else
counts. It catches a missing provider, a missing or shared store, duplicate sort keys, a provider
that drops the `ListRequest`, a page bound to the wrong view model, and a page that throws while it
is being built.

If you can run the app, also check:

- [ ] The list loads, shows the total count, scrolls to the end with no duplicates, and pull to
      refresh works.
- [ ] Search narrows the list. Sort offers your options and the default is first. The filter
      applies and clears (if present).
- [ ] Tap opens the detail. Edit opens the edit page (or is hidden when the entity is read-only).
- [ ] Editing a field and pressing back asks to discard. Keep editing stays.
- [ ] Saving with invalid data shows your validation message. Valid data saves and shows the detail
      (or what `ResolveAfterSave` says), and back returns to the list.
- [ ] Add creates a new entity. Select mode (if used) returns the picked items.

If you cannot run the app, say which checks you did not do.

## Domain contract test

`EntityFlowContract.Verify` (in Honu.Maui.EntityFlow) checks the wiring against the app's real
service registration. The app owner sets the test up once, and it then covers every entity:

```csharp
[Fact]
public void Every_entity_is_wired_for_EntityFlow()
{
    var services = MauiApp.CreateBuilder()
        .UseHonuNavigation(options => options.UseShell())   // as in MauiProgram
        .UseMyDomain()                                       // the app's own registration
        .Build()
        .Services;

    _ = new App(/* … */);   // application resources for the pages; not started

    var report = EntityFlowContract.Verify(services, options => options
        .RequireProvidersFor(typeof(Customer).Assembly));

    Assert.True(report.IsValid, report.ToString());
}
```

- `RequireProvidersFor(assembly)` requires a provider for every public `IModelEntity` class there.
  Use `Ignore<T>()` for entities that intentionally have no screens. Do not add one just to make
  the test pass.
- Detail pages need an instance. Entities without a public parameterless constructor (XPO) need
  `UseEntity<T>(() => …)`. Otherwise the detail page is listed under "Not checked".
- The test project references the app's `net11.0` target (add `net11.0` to the app's
  `TargetFrameworks`, with `OutputType` `Exe` only for the platform targets) and installs an inline
  `IDispatcher` (see `TestSetup.cs` and the dispatcher stubs in `tests/Shared`). If the domain is in its
  own `net11.0` library, the test references just that library.

When the test fails, fix the wiring it names. Do not change the test or weaken its options.

## Definition of done

- The domain contract test passes.
- Only the per-entity files and the registration lines changed. No navigation, toolbar or save code
  outside the base classes and the provider.
- The app builds with no new warnings. Bindings are compiled (`x:DataType` on pages and item
  templates).
- Validation messages are user-facing sentences.
- The summary lists the files added, the store registration, the entry point, and what was and
  was not verified.
