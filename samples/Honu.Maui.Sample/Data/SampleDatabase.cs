namespace Honu.Maui.Sample;

/// <summary>
/// The "database" of customers and orders: two in-memory tables with seed data.
/// </summary>
public sealed class SampleDatabase
{
    private static readonly string[] Cities = ["Praha", "Brno", "Ostrava", "Plzeň", "Olomouc"];

    private static readonly string[] Names =
    [
        "Adámek", "Bartoš", "Čermák", "Dvořák", "Fiala", "Hájek", "Horák", "Jelínek", "Kolář", "Král",
        "Krejčí", "Kučera", "Marek", "Navrátil", "Novák", "Pokorný", "Procházka", "Růžička", "Svoboda",
        "Šimek", "Tichý", "Urban", "Veselý", "Vlček", "Zeman", "Beneš", "Doležal", "Holub", "Kopecký",
        "Mach", "Moravec", "Musil", "Pospíšil", "Sedláček", "Štěpánek", "Vacek", "Valenta", "Wagner",
    ];

    public SampleDatabase()
    {
        for (var i = 0; i < Names.Length; i++)
        {
            Customers.Add(new Customer
            {
                Id = i + 1,
                Name = Names[i],
                City = Cities[i % Cities.Length],
                Email = $"{Names[i].ToLowerInvariant()}@example.com",
                Phone = $"+1 202 555 01{i:00}",
                Web = "www.example.com",
                IsActive = i % 7 != 0,
            });
        }

        for (var i = 0; i < 60; i++)
        {
            var customer = Customers[(i * 5) % Customers.Count];
            Orders.Add(new Order
            {
                Id = i + 1,
                Number = $"2026-{i + 1:0000}",
                CustomerId = customer.Id,
                CustomerName = customer.Name,
                DeliveryAddress = i % 3 == 0 ? $"Main street {i + 1}, {customer.City}" : string.Empty,
                Total = 150 + ((i * 397) % 9000),
                Date = new DateTime(2026, 1, 1).AddDays(i * 5),
            });
        }
    }

    public List<Customer> Customers { get; } = [];

    public List<Order> Orders { get; } = [];
}
