namespace Honu.Maui.Sample;

/// <summary>
/// App operations on customers that are not an edit on the edit page. EntityFlow stores read and save;
/// anything else, such as deleting, belongs to a service of the app.
/// </summary>
public sealed class CustomerService(SampleDatabase database)
{
    /// <summary>
    /// Switches the customer between active and inactive and returns the new state.
    /// </summary>
    public Task<Customer> ToggleActiveAsync(Customer customer)
    {
        lock (database.Customers)
        {
            var row = database.Customers.Single(c => c.Id == customer.Id);
            row.IsActive = !row.IsActive;
            return Task.FromResult(row.Copy());
        }
    }

    public Task DeleteAsync(Customer customer)
    {
        lock (database.Customers)
        {
            database.Customers.RemoveAll(c => c.Id == customer.Id);
            return Task.CompletedTask;
        }
    }
}
