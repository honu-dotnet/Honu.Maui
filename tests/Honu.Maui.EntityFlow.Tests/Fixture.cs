using CommunityToolkit.Mvvm.Input;
using Honu.Maui.EntityFlow;
using Honu.Maui.Navigation;

namespace Honu.Maui.Tests;

/// <summary>
/// Wires EntityFlow over a fake navigation host with a root page.
/// </summary>
internal sealed class Fixture
{
    public Fixture(bool withErrorHandler = false, Action<IServiceCollection>? extraServices = null, Action<EntityFlowOptions>? configure = null)
    {
        CustomerWorkflowProvider.AfterSave = null;
        Host = new FakeNavigationHost();
        Root = new ContentPage { Title = "root" };
        Host.Fake.PushAsync(Root);

        var services = new ServiceCollection();
        services.AddSingleton<INavigationHost>(Host);
        services.AddSingleton<INavigationService>(sp => new NavigationService(Host, sp.GetServices<IPageNavigationInterceptor>()));
        services.AddSingleton(Store);
        extraServices?.Invoke(services);
        services.AddSingleton<IEntityFlowDialogService>(Dialogs);

        if (withErrorHandler)
        {
            services.AddSingleton<IEntityFlowErrorHandler>(Errors);
        }

        services.AddHonuEntityFlow(o =>
        {
            o.PageSize = 3;
            o.AddProvider<CustomerWorkflowProvider>();
            configure?.Invoke(o);
        });

        Services = services.BuildServiceProvider();

        foreach (var name in new[] { "Alice", "Bob", "Carol", "Dave", "Anna", "Eve", "Frank" })
        {
            Store.Rows.Add(new Customer { Id = Store.Rows.Count + 1, Name = name });
        }
    }

    public FakeNavigationHost Host { get; }

    public ContentPage Root { get; }

    public InMemoryCustomerStore Store { get; } = new();

    public FakeDialogs Dialogs { get; } = new();

    public RecordingErrorHandler Errors { get; } = new();

    public IServiceProvider Services { get; }

    public IEntityFlowNavigator Navigator => Services.GetRequiredService<IEntityFlowNavigator>();

    public INavigationService Navigation => Services.GetRequiredService<INavigationService>();

    public IReadOnlyList<Page> Stack => Host.Fake.NavigationStack;

    public Page Top => Stack[^1];

    /// <summary>
    /// The fake host raises no page events, so appearing is driven by the tests.
    /// </summary>
    public async Task<TViewModel> AppearAsync<TViewModel>()
        where TViewModel : class
    {
        var vm = Assert.IsAssignableFrom<TViewModel>(Top.BindingContext);
        await ((IPageLifecycleAware)vm).OnAppearingAsync();
        return vm;
    }

    public async Task<CustomerListViewModel> OpenListAsync(ListRequest? request = null)
    {
        await Navigator.OpenListAsync<Customer>(request);
        return await AppearAsync<CustomerListViewModel>();
    }

    public static Task ExecuteAsync(System.Windows.Input.ICommand command) => ((IAsyncRelayCommand)command).ExecuteAsync(null);
}
