namespace Honu.Maui.Tests;

public class DialogServiceTests : PopupTestBase
{
    private readonly AnswerViewModel _viewModel = new();

    private async Task<Task<Navigation.NavigationResult<int>>> OpenAsync()
    {
        var showing = Dialogs.ShowForResultAsync<int>(new ContentView { BindingContext = _viewModel });
        await UntilAsync(() => OpenPopups == 1);
        return showing;
    }

    [Fact]
    public async Task Completing_closes_the_dialog_and_returns_the_value()
    {
        var showing = await OpenAsync();
        Assert.Same(Page, Navigation.CurrentPage);

        await _viewModel.Handle!.CompleteAsync(4);

        var result = await showing;
        Assert.True(result.IsConfirmed);
        Assert.Equal(4, result.Value);
        Assert.Equal(0, OpenPopups);
    }

    [Fact]
    public async Task Cancelling_returns_no_value()
    {
        var showing = await OpenAsync();

        await _viewModel.Handle!.CancelAsync();

        Assert.False((await showing).IsConfirmed);
    }

    [Fact]
    public async Task Navigation_that_removes_the_dialog_cancels_it()
    {
        var showing = await OpenAsync();

        await Page.Navigation.PopModalAsync();

        Assert.False((await showing).IsConfirmed);
    }

    [Fact]
    public async Task Content_must_accept_the_result()
        => await Assert.ThrowsAsync<InvalidOperationException>(() => Dialogs.ShowForResultAsync<string>(new ContentView { BindingContext = _viewModel }));
}
