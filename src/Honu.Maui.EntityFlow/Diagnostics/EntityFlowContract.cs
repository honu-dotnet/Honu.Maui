using System.Reflection;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// Checks that an app's domain is wired the way EntityFlow expects: every entity has a provider, every
/// provider has a store, and the provider's pages are bound to the right view models. Meant for a unit
/// test over the app's real service registration, so a missing or wrongly wired entity fails the build
/// instead of the user's first tap.
/// </summary>
/// <example>
/// <code>
/// EntityFlowContract.Verify(services, o => o.RequireProvidersFor(typeof(Customer).Assembly)).ThrowIfInvalid();
/// </code>
/// </example>
public static class EntityFlowContract
{
    private static readonly MethodInfo VerifyProviderMethod =
        typeof(EntityFlowContract).GetMethod(nameof(VerifyProvider), BindingFlags.NonPublic | BindingFlags.Static)!;

    /// <summary>
    /// Runs the checks against <paramref name="services"/> (the app's built service provider).
    /// </summary>
    public static EntityFlowContractReport Verify(IServiceProvider services, Action<EntityFlowContractOptions>? configure = null)
    {
        ArgumentNullException.ThrowIfNull(services);
        var options = new EntityFlowContractOptions();
        configure?.Invoke(options);
        var report = new EntityFlowContractReport();

        IEntityWorkflowRegistry registry;
        IReadOnlyList<IEntityWorkflowProvider> providers;

        try
        {
            registry = services.GetRequiredService<IEntityWorkflowRegistry>();
            providers = services.GetServices<IEntityWorkflowProvider>().ToList();
        }
        catch (Exception ex)
        {
            report.Problem($"EntityFlow is not registered or its registry cannot be created: {ex.Message}");
            return report;
        }

        foreach (var entityType in options.RequiredEntityTypes.Where(t => !options.IgnoredEntityTypes.Contains(t)))
        {
            if (!registry.IsSupported(entityType))
            {
                report.Problem($"{entityType.Name}: no workflow provider is registered (options.AddProvider<…>() in UseHonuEntityFlow).");
            }
        }

        foreach (var provider in providers.Where(p => !options.IgnoredEntityTypes.Contains(p.EntityType)))
        {
            var typed = typeof(IEntityWorkflowProvider<>).MakeGenericType(provider.EntityType);

            if (!typed.IsInstanceOfType(provider))
            {
                report.Problem($"{provider.EntityType.Name}: provider {provider.GetType().Name} does not implement IEntityWorkflowProvider<{provider.EntityType.Name}>; derive it from EntityWorkflowProvider<{provider.EntityType.Name}>.");
                continue;
            }

            VerifyProviderMethod.MakeGenericMethod(provider.EntityType).Invoke(null, [services, provider, options, report]);
        }

        return report;
    }

    private static void VerifyProvider<TEntity>(IServiceProvider services, IEntityWorkflowProvider<TEntity> provider, EntityFlowContractOptions options, EntityFlowContractReport report)
        where TEntity : class, IModelEntity
    {
        var name = typeof(TEntity).Name;
        VerifyStore<TEntity>(services, name, report);
        VerifyKeyedStores<TEntity>(services, name, report);

        if (!options.CreatePages)
        {
            return;
        }

        var list = VerifyPage<IEntityListViewModel, EntityListViewModel<TEntity>>(report, name, "list page", () => provider.CreateListPage(new ListRequest()));

        var select = VerifyPage<IEntityListViewModel, EntityListViewModel<TEntity>>(report, name, "select-mode list page", () => provider.CreateListPage(new ListRequest { IsSelectMode = true }));
        if (select is not null && !select.IsSelectMode)
        {
            report.Problem($"{name}: the list view model ignores the ListRequest it was given (select mode is off); pass the request from CreateListPage to the view model.");
        }

        VerifyPage<IEntityEditViewModel, EntityEditViewModel<TEntity>>(report, name, "edit page for a new entity", () => provider.CreateEditPage(provider.CreateEditContext(null)));

        if (options.CreateEntity<TEntity>() is { } entity)
        {
            VerifyPage<IEntityDetailViewModel, EntityDetailViewModel<TEntity>>(report, name, "detail page", () => provider.CreateDetailPage(entity));
            VerifyPage<IEntityEditViewModel, EntityEditViewModel<TEntity>>(report, name, "edit page for an existing entity", () => provider.CreateEditPage(provider.CreateEditContext(entity)));
        }
        else
        {
            report.Skip($"{name}: detail page not created, no instance available (UseEntity<{name}>(…) to provide one).");
        }

        if (list is not null)
        {
            Page? filterPage = null;

            try
            {
                filterPage = provider.CreateFilterPage(list);
            }
            catch (Exception ex)
            {
                report.Problem($"{name}: creating the filter page failed: {Describe(ex)}");
            }

            if (filterPage is not null && filterPage.BindingContext is not IEntityFilterViewModel)
            {
                report.Problem($"{name}: the filter page's BindingContext is {TypeName(filterPage.BindingContext)}, expected an EntityFilterViewModel.");
            }
        }
    }

    private static void VerifyStore<TEntity>(IServiceProvider services, string name, EntityFlowContractReport report)
        where TEntity : class, IModelEntity
    {
        IEntityStore<TEntity>? first;
        IEntityStore<TEntity>? second;

        try
        {
            first = services.GetService<IEntityStore<TEntity>>();
            second = services.GetService<IEntityStore<TEntity>>();
        }
        catch (Exception ex)
        {
            report.Problem($"{name}: IEntityStore<{name}> cannot be created: {Describe(ex)}");
            return;
        }

        if (first is null || second is null)
        {
            // A provider may build its store another way; only report what EntityFlow apps conventionally do.
            report.Skip($"{name}: no IEntityStore<{name}> in the container; the store was not checked.");
            return;
        }

        VerifyStoreInstances(first, second, name, $"IEntityStore<{name}>", report);
    }

    /// <summary>
    /// Checks the stores registered under a service key. The container does not tell their keys, only their order.
    /// </summary>
    private static void VerifyKeyedStores<TEntity>(IServiceProvider services, string name, EntityFlowContractReport report)
        where TEntity : class, IModelEntity
    {
        if (services is not IKeyedServiceProvider)
        {
            return;
        }

        List<IEntityStore<TEntity>> first;
        List<IEntityStore<TEntity>> second;

        try
        {
            first = services.GetKeyedServices<IEntityStore<TEntity>>(KeyedService.AnyKey).ToList();
            second = services.GetKeyedServices<IEntityStore<TEntity>>(KeyedService.AnyKey).ToList();
        }
        catch (Exception ex)
        {
            report.Problem($"{name}: a keyed IEntityStore<{name}> cannot be created: {Describe(ex)}");
            return;
        }

        for (var i = 0; i < first.Count; i++)
        {
            VerifyStoreInstances(first[i], second[i], name, $"keyed IEntityStore<{name}> ({i + 1} of {first.Count})", report);
        }
    }

    /// <summary>
    /// Checks two instances resolved from the same registration, described by <paramref name="what"/>.
    /// </summary>
    private static void VerifyStoreInstances<TEntity>(IEntityStore<TEntity> first, IEntityStore<TEntity> second, string name, string what, EntityFlowContractReport report)
        where TEntity : class, IModelEntity
    {
        if (ReferenceEquals(first, second))
        {
            report.Problem($"{name}: {what} is not transient; every view model must get its own store (edit sessions would be shared).");
        }

        IReadOnlyList<SortOption> sorts;

        try
        {
            sorts = first.SortOptions;
        }
        catch (Exception ex)
        {
            report.Problem($"{name}: reading the sort options of {what} failed: {Describe(ex)}");
            return;
        }

        foreach (var duplicate in sorts.GroupBy(s => s.Key).Where(g => g.Count() > 1))
        {
            report.Problem($"{name}: sort key '{duplicate.Key}' is registered {duplicate.Count()} times in {what}.");
        }

        foreach (var sort in sorts.Where(s => string.IsNullOrWhiteSpace(s.Key) || string.IsNullOrWhiteSpace(s.DisplayName)))
        {
            report.Problem($"{name}: a sort option of {what} has an empty key or display name ('{sort.Key}', '{sort.DisplayName}').");
        }
    }

    /// <summary>
    /// Accepts the base view model of the entity, or the app's own implementation of the contract. A base view
    /// model of another entity is a mistake.
    /// </summary>
    private static TContract? VerifyPage<TContract, TBase>(EntityFlowContractReport report, string name, string what, Func<Page> create)
        where TContract : class
        where TBase : class, TContract
    {
        Page? page;

        try
        {
            page = create();
        }
        catch (Exception ex)
        {
            report.Problem($"{name}: creating the {what} failed: {Describe(ex)}");
            return null;
        }

        if (page is null)
        {
            report.Problem($"{name}: the provider returned no {what}.");
            return null;
        }

        if (page.BindingContext is not TContract viewModel || (viewModel is not TBase && DerivesFromAny(viewModel.GetType(), typeof(TBase).GetGenericTypeDefinition())))
        {
            report.Problem($"{name}: the {what}'s BindingContext is {TypeName(page.BindingContext)}, expected {FriendlyName(typeof(TBase))} or your own {typeof(TContract).Name}.");
            return null;
        }

        return viewModel;
    }

    private static bool DerivesFromAny(Type type, Type genericBase)
    {
        for (var t = type; t is not null; t = t.BaseType)
        {
            if (t.IsGenericType && t.GetGenericTypeDefinition() == genericBase)
            {
                return true;
            }
        }

        return false;
    }

    private static string Describe(Exception ex)
    {
        var inner = ex is TargetInvocationException { InnerException: { } e } ? e : ex;
        return $"{inner.GetType().Name}: {inner.Message}";
    }

    private static string TypeName(object? value) => value is null ? "null" : value.GetType().Name;

    private static string FriendlyName(Type type)
        => type.IsGenericType
            ? $"{type.Name[..type.Name.IndexOf('`', StringComparison.Ordinal)]}<{string.Join(", ", type.GetGenericArguments().Select(a => a.Name))}>"
            : type.Name;
}
