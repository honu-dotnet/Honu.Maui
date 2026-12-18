using Honu.Maui.EntityFlow;
using Microsoft.Extensions.DependencyInjection;

namespace Honu.Maui.Sample;

/// <summary>
/// Store of orders: sort options, search and the restriction to one customer.
/// </summary>
public static class OrderStore
{
    public static IServiceCollection AddOrderStore(this IServiceCollection services)
    {
        var options = new InMemoryQueryOptions<Order>()
            .AddSort("date_desc", "Newest first", q => q.OrderByDescending(o => o.Date))
            .AddSort("total_desc", "Highest total", q => q.OrderByDescending(o => o.Total))
            .AddSort("number", "Number", q => q.OrderBy(o => o.Number))
            .UseSearch((q, text) => q.Where(o => o.Number.Contains(text, StringComparison.OrdinalIgnoreCase)
                                              || o.CustomerName.Contains(text, StringComparison.CurrentCultureIgnoreCase)))
            .UseFilter((q, filter) => filter is OrderFilter { CustomerId: var id } ? q.Where(o => o.CustomerId == id) : q);

        return services.AddTransient<IEntityStore<Order>>(
            sp => new InMemoryEntityStore<Order>(sp.GetRequiredService<SampleDatabase>().Orders, options));
    }
}
