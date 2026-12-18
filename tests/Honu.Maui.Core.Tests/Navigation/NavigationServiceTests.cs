using Honu.Maui.Navigation;

namespace Honu.Maui.Tests;

public class NavigationServiceTests
{
    private static (NavigationService Service, FakeNavigationHost Host) Create(params IPageNavigationInterceptor[] interceptors)
    {
        var host = new FakeNavigationHost();
        host.Fake.PushAsync(new ContentPage { Title = "root" });
        return (new NavigationService(host, interceptors), host);
    }

    [Fact]
    public async Task Interceptors_run_in_order_around_push()
    {
        var log = new List<string>();
        var (service, host) = Create(new RecordingInterceptor(log, "b", 10), new RecordingInterceptor(log, "a", 0));

        var page = new ContentPage();
        await service.PushAsync(page);

        Assert.Equal(["a:before:False", "b:before:False", "a:after", "b:after"], log);
        Assert.Same(page, service.CurrentPage);
        Assert.Equal(2, host.Fake.NavigationStack.Count);
    }

    [Fact]
    public async Task Push_during_push_is_ignored()
    {
        var gate = new TaskCompletionSource();
        var slow = new SlowInterceptor(gate.Task);
        var (service, host) = Create(slow);

        var first = service.PushAsync(new ContentPage());
        Assert.True(service.IsNavigating);
        await service.PushAsync(new ContentPage());
        gate.SetResult();
        await first;

        Assert.Equal(2, host.Fake.NavigationStack.Count);
        Assert.False(service.IsNavigating);
    }

    [Fact]
    public async Task ReplaceTopCount_removes_pages_below_the_new_one()
    {
        var (service, host) = Create();
        var a = new ContentPage();
        var b = new ContentPage();
        await service.PushAsync(a);
        await service.PushAsync(b);

        var c = new ContentPage();
        await service.PushAsync(c, NavigationOptions.Default.UsePagesToRemove(2));

        Assert.Equal(["root", null], host.Fake.NavigationStack.Select(p => p.Title).Take(1).Append(null));
        Assert.Equal(2, host.Fake.NavigationStack.Count);
        Assert.Same(c, host.Fake.NavigationStack[^1]);
    }

    [Fact]
    public async Task Shell_null_root_entry_is_not_a_page()
    {
        // Shell reports its root content as a null entry at NavigationStack[0].
        var host = new FakeNavigationHost();
        await host.Fake.PushAsync(null!);
        var service = new NavigationService(host, []);
        var a = new ContentPage();
        var b = new ContentPage();
        await service.PushAsync(a);
        await service.PushAsync(b);

        Assert.Equal([a, b], service.NavigationStack);

        var c = new ContentPage();
        await service.PushAsync(c, NavigationOptions.Default.UsePagesToRemove(2));

        Assert.Equal([c], service.NavigationStack);
        Assert.Same(c, service.CurrentPage);
        Assert.Equal(2, host.Fake.NavigationStack.Count);
    }

    [Fact]
    public async Task ReplacePages_removes_exact_pages()
    {
        var (service, host) = Create();
        var a = new ContentPage();
        var b = new ContentPage();
        await service.PushAsync(a);
        await service.PushAsync(b);

        await service.PushAsync(new ContentPage(), NavigationOptions.Default.UseReplacePages([a]));

        Assert.DoesNotContain(a, host.Fake.NavigationStack);
        Assert.Contains(b, host.Fake.NavigationStack);
    }

    [Fact]
    public async Task Push_for_result_completes_with_value_and_pops()
    {
        var log = new List<string>();
        var (service, host) = Create(new RecordingInterceptor(log, "i", 0));
        var vm = new ResultViewModel();
        var page = new ContentPage { BindingContext = vm };

        var resultTask = service.PushForResultAsync<string>(page);
        await Task.Yield();
        Assert.Contains("i:before:True", log);

        await vm.Handle!.CompleteAsync("picked");
        var result = await resultTask;

        Assert.True(result.IsConfirmed);
        Assert.Equal("picked", result.Value);
        Assert.Single(host.Fake.NavigationStack);
        Assert.Equal(1, vm.Destroyed);
    }

    [Fact]
    public async Task Push_for_result_is_cancelled_when_page_is_removed()
    {
        var (service, _) = Create();
        var vm = new ResultViewModel();
        var page = new ContentPage { BindingContext = vm };

        var resultTask = service.PushForResultAsync<string>(page);
        await Task.Yield();
        service.RemovePages([page]);
        var result = await resultTask;

        Assert.False(result.IsConfirmed);
        Assert.Null(result.Value);
    }

    [Fact]
    public async Task Push_for_result_requires_acceptor()
    {
        var (service, _) = Create();
        await Assert.ThrowsAsync<InvalidOperationException>(() => service.PushForResultAsync<string>(new ContentPage()));
    }

    [Fact]
    public async Task Back_guard_is_attached_for_guarded_binding_context()
    {
        var (service, host) = Create();
        var page = new ContentPage { BindingContext = new GuardViewModel(allow: false) };
        await service.PushAsync(page);

        Assert.False(await host.UserBackAsync());
        Assert.Same(page, service.CurrentPage);

        await service.PopAsync(); // programmatic pop ignores guards
        Assert.Single(host.Fake.NavigationStack);
    }

    [Fact]
    public async Task Pop_marks_page_destroyed_once()
    {
        var (service, _) = Create();
        var vm = new ResultViewModel();
        await service.PushAsync(new ContentPage { BindingContext = vm });

        await service.PopAsync();
        await service.PopAsync();

        Assert.Equal(1, vm.Destroyed);
    }

    [Fact]
    public async Task Prepare_root_runs_interceptors_and_tracks()
    {
        var log = new List<string>();
        var (service, host) = Create(new RecordingInterceptor(log, "i", 0));
        var root = host.Fake.NavigationStack[0];

        await service.PrepareRootPageAsync(root);

        Assert.Equal(["i:before:False", "i:after"], log);
        Assert.True(service.IsTracked(root));
    }

    [Fact]
    public async Task GoTo_requires_shell_host()
    {
        var (service, _) = Create();
        await Assert.ThrowsAsync<NotSupportedException>(() => service.GoToAsync("//x"));
    }
}
