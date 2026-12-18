namespace Honu.Maui.Tests;

public class WaitFormTests : PopupTestBase
{
    [Fact]
    public async Task Quick_work_does_not_show_the_form()
    {
        var shown = false;
        Application.Current!.ModalPushed += (_, _) => shown = true;

        Assert.Equal(1, await WaitForm.RunAsync("Working", () => Task.FromResult(1)));

        await Task.Delay(100);
        Assert.False(shown);
    }

    [Fact]
    public async Task Form_is_open_while_the_work_runs()
    {
        var work = new TaskCompletionSource<int>();
        var running = WaitForm.RunAsync("Working", () => work.Task);
        await UntilAsync(() => OpenPopups == 1);

        work.SetResult(7);

        Assert.Equal(7, await running);
        Assert.Equal(0, OpenPopups);
    }

    [Fact]
    public async Task Failed_work_closes_the_form_and_throws()
    {
        var work = new TaskCompletionSource();
        var running = WaitForm.RunAsync("Working", () => work.Task);
        await UntilAsync(() => OpenPopups == 1);

        work.SetException(new TimeoutException());

        await Assert.ThrowsAsync<TimeoutException>(() => running);
        Assert.Equal(0, OpenPopups);
    }

    [Fact]
    public async Task Form_under_a_dialog_closes_after_it()
    {
        var work = new TaskCompletionSource();
        var running = WaitForm.RunAsync("Working", () => work.Task);
        await UntilAsync(() => OpenPopups == 1);

        var viewModel = new AnswerViewModel();
        var dialog = Dialogs.ShowForResultAsync<int>(new ContentView { BindingContext = viewModel });
        await UntilAsync(() => OpenPopups == 2);
        work.SetResult();
        await Task.Delay(50);
        Assert.False(running.IsCompleted);

        await viewModel.Handle!.CompleteAsync(1);
        await dialog;
        await running;
        Assert.Equal(0, OpenPopups);
    }
}
