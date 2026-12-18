using CommunityToolkit.Mvvm.Input;
using Honu.Maui.EntityFlow.Controls;

namespace Honu.Maui.Tests;

public class InteractiveLabelTests
{
    private static Fixture CreateFixture(FakeLauncher launcher)
        => new(withErrorHandler: true, extraServices: s => s.AddSingleton<IEntityFlowLauncher>(launcher));

    [Fact]
    public async Task ShowDetail_opens_the_detail_of_the_entity()
    {
        var f = CreateFixture(new FakeLauncher());
        var customer = f.Store.Rows[2].Copy();
        var label = new InteractiveLabel { TapAction = InteractiveLabelAction.ShowDetail, Entity = customer, Text = customer.Name, Services = f.Services };

        Assert.True(label.IsInteractive);
        Assert.Equal(TextDecorations.Underline, label.TextDecorations);

        await label.TapAsync();

        Assert.Same(customer, Assert.IsType<CustomerDetailViewModel>(f.Top.BindingContext).ModelInstance);
    }

    [Fact]
    public async Task ShowDetail_of_an_entity_without_provider_goes_to_the_error_handler()
    {
        var f = CreateFixture(new FakeLauncher());
        var label = new InteractiveLabel { TapAction = InteractiveLabelAction.ShowDetail, Entity = new UnregisteredEntity(), Services = f.Services };

        await label.TapAsync();

        Assert.IsType<InvalidOperationException>(Assert.Single(f.Errors.Errors));
    }

    [Fact]
    public async Task Phone_that_cannot_be_dialled_offers_to_copy_the_number()
    {
        var launcher = new FakeLauncher { CanDial = false };
        var f = CreateFixture(launcher);
        f.Dialogs.Confirm = true;
        var label = new InteractiveLabel { TapAction = InteractiveLabelAction.Phone, Text = " +420 123 456 789 ", Services = f.Services };

        await label.TapAsync();

        Assert.Equal(["+420 123 456 789"], launcher.Dialled);
        Assert.Equal(1, f.Dialogs.ConfirmCount);
        Assert.Equal(["+420 123 456 789"], launcher.Copied);
    }

    [Fact]
    public async Task Email_and_link_open_through_the_launcher()
    {
        var launcher = new FakeLauncher { CanOpen = true };
        var f = CreateFixture(launcher);

        await new InteractiveLabel { TapAction = InteractiveLabelAction.Email, Text = "anna@example.com", Services = f.Services }.TapAsync();
        await new InteractiveLabel { TapAction = InteractiveLabelAction.Uri, Text = "www.example.com/a", Services = f.Services }.TapAsync();

        Assert.Equal(["mailto:anna@example.com", "https://www.example.com/a"], launcher.Opened);
        Assert.Equal(0, f.Dialogs.ConfirmCount);
    }

    [Fact]
    public async Task Command_takes_priority_and_empty_text_is_not_interactive()
    {
        var launcher = new FakeLauncher();
        var f = CreateFixture(launcher);
        object? received = null;
        var label = new InteractiveLabel
        {
            TapAction = InteractiveLabelAction.Phone,
            Text = "123",
            Command = new RelayCommand<object?>(p => received = p),
            CommandParameter = "param",
            Services = f.Services,
        };

        await label.TapAsync();

        Assert.Equal("param", received);
        Assert.Empty(launcher.Dialled);

        var plain = new InteractiveLabel { TapAction = InteractiveLabelAction.Phone, Text = " " };
        Assert.False(plain.IsInteractive);
        Assert.Equal(TextDecorations.None, plain.TextDecorations);
    }

    [Fact]
    public void ClickableDetailItem_forwards_to_its_label()
    {
        var customer = new Customer { Id = 5, Name = "Eve" };
        var item = new ClickableDetailItem { Title = "Customer", Text = "Eve", TapAction = InteractiveLabelAction.ShowDetail, Entity = customer };

        Assert.Equal("Customer", item.TitleLabel.Text);
        Assert.Equal("Eve", item.InteractiveLabel.Text);
        Assert.Same(customer, item.InteractiveLabel.Entity);
        Assert.True(item.InteractiveLabel.IsInteractive);
    }
}
