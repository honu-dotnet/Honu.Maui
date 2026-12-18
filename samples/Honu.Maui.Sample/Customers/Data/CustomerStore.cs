using Honu.Maui.EntityFlow;
using Microsoft.Extensions.DependencyInjection;

namespace Honu.Maui.Sample;

/// <summary>
/// Stores of customers: the default one and one for the directory page, which sorts differently.
/// </summary>
public static class CustomerStore
{
    /// <summary>
    /// Service key of the directory's store.
    /// </summary>
    public const string Directory = "customer-directory";

    /// <summary>
    /// Prefilter: active customers only. Passed in <see cref="ListRequest.PreFilterCode"/>.
    /// </summary>
    public const string ActiveOnly = "active";

    /// <summary>
    /// Key of the sort by city.
    /// </summary>
    public const string SortByCity = "city";

    public static IServiceCollection AddCustomerStore(this IServiceCollection services)
    {
        var options = new InMemoryQueryOptions<Customer>()
            .AddSort("name", "Name", q => q.OrderBy(c => c.Name))
            .AddSort(SortByCity, "City", q => q.OrderBy(c => c.City).ThenBy(c => c.Name))
            .AddPreFilter(ActiveOnly, q => q.Where(c => c.IsActive))
            .UseSearch((q, text) => q.Where(c => c.Name.Contains(text, StringComparison.CurrentCultureIgnoreCase)
                                              || c.Email.Contains(text, StringComparison.CurrentCultureIgnoreCase)))
            .UseFilter((q, filter) => filter is CustomerFilter customerFilter ? Filter(q, customerFilter) : q);

        var directoryOptions = new InMemoryQueryOptions<Customer>()
            .AddSort("active", "Active first", q => q.OrderByDescending(c => c.IsActive).ThenBy(c => c.Name))
            .AddSort("newest", "Newest first", q => q.OrderByDescending(c => c.Id));

        services.AddTransient<IEntityStore<Customer>>(sp => Create(sp, options));
        services.AddKeyedTransient<IEntityStore<Customer>>(Directory, (sp, _) => Create(sp, directoryOptions));
        services.AddSingleton<CustomerService>();
        return services;
    }

    private static InMemoryEntityStore<Customer> Create(IServiceProvider services, InMemoryQueryOptions<Customer> options)
        => new(services.GetRequiredService<SampleDatabase>().Customers, options);

    private static IQueryable<Customer> Filter(IQueryable<Customer> customers, CustomerFilter filter)
    {
        if (!string.IsNullOrEmpty(filter.City))
        {
            customers = customers.Where(c => c.City.Contains(filter.City, StringComparison.CurrentCultureIgnoreCase));
        }

        return filter.OnlyActive ? customers.Where(c => c.IsActive) : customers;
    }
}
