using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public class EntityWorkflowRegistryTests
{
    [Fact]
    public void Duplicate_provider_throws()
    {
        var provider = new CustomerWorkflowProvider(new ServiceCollection().BuildServiceProvider());
        Assert.Throws<ArgumentException>(() => new EntityWorkflowRegistry([provider, provider]));
    }

    [Fact]
    public void Unregistered_type_gets_an_unsupported_provider()
    {
        var registry = new EntityWorkflowRegistry([]);

        Assert.False(registry.IsSupported(typeof(Customer)));
        var provider = registry.GetProvider<Customer>();
        Assert.False(provider.CanOpenDetail(new Customer()));
        Assert.Throws<NotSupportedException>(() => provider.CreateListPage(new ListRequest()));
    }
}
