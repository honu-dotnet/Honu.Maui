using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public class EditContextTests
{
    [Fact]
    public void Editing_nothing_is_refused()
        => Assert.Throws<ArgumentNullException>(() => new EditContext<Customer>(null, isNew: false));

    [Fact]
    public void New_entity_may_come_with_a_template_or_without()
    {
        var template = new Customer { Name = "Anna" };

        Assert.Null(new EditContext<Customer>(null, isNew: true).Model);
        Assert.Same(template, new EditContext<Customer>(template, isNew: true).Model);
    }
}
