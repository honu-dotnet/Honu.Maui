using Honu.Maui.EntityFlow;
using Honu.Maui.Popups;

namespace Honu.Maui.Tests;

public class SaveWaitFormTests
{
    private readonly FakeWaitForm _waitForm = new();

    private async Task<(Fixture Fixture, CustomerEditViewModel Edit)> OpenEditAsync(Action<EntityFlowOptions>? configure = null)
    {
        var fixture = new Fixture(
            withErrorHandler: true,
            extraServices: services => services.AddSingleton<IWaitForm>(_waitForm),
            configure: configure);
        await fixture.Navigator.CreateAsync<Customer>();
        var edit = await fixture.AppearAsync<CustomerEditViewModel>();
        edit.ModelInstance!.Name = "Zoe";
        return (fixture, edit);
    }

    [Fact]
    public async Task Only_the_saving_runs_under_the_form()
    {
        var (f, edit) = await OpenEditAsync(o => o.Texts.Saving = "Please wait");
        var rowsWhenOpened = 0;
        var rowsWhenClosed = 0;
        object? pageWhenClosed = null;
        _waitForm.Opened = () => rowsWhenOpened = f.Store.Rows.Count;
        _waitForm.Closed = () => (rowsWhenClosed, pageWhenClosed) = (f.Store.Rows.Count, f.Top.BindingContext);

        await edit.SaveCommand.ExecuteAsync(null);

        Assert.Equal(["Please wait"], _waitForm.Messages);
        Assert.Equal((7, 8), (rowsWhenOpened, rowsWhenClosed));
        Assert.Same(edit, pageWhenClosed);
        Assert.NotSame(edit, f.Top.BindingContext);
    }

    [Fact]
    public async Task Failed_validation_does_not_open_the_form()
    {
        var (f, edit) = await OpenEditAsync();
        edit.FailValidation = true;

        await edit.SaveCommand.ExecuteAsync(null);

        Assert.Empty(_waitForm.Messages);
        Assert.Single(f.Errors.Errors);
    }

    [Fact]
    public async Task Options_turn_the_form_off()
    {
        var (f, edit) = await OpenEditAsync(o => o.ShowWaitFormOnSave = false);

        await edit.SaveCommand.ExecuteAsync(null);

        Assert.Empty(_waitForm.Messages);
        Assert.Equal(8, f.Store.Rows.Count);
    }

    [Fact]
    public async Task View_model_turns_the_form_off()
    {
        var (f, edit) = await OpenEditAsync();
        edit.HidesWaitForm = true;

        await edit.SaveCommand.ExecuteAsync(null);

        Assert.Empty(_waitForm.Messages);
        Assert.Equal(8, f.Store.Rows.Count);
    }
}
