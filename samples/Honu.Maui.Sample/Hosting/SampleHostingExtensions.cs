using Honu.Maui.EntityFlow;
using Honu.Maui.Sample;
using Microsoft.Extensions.DependencyInjection;

namespace Microsoft.Maui.Hosting;

/// <summary>
/// Registration of the sample.
/// </summary>
public static class SampleHostingExtensions
{
    /// <summary>
    /// Registers Honu, the sample domain and its use cases.
    /// </summary>
    public static MauiAppBuilder UseHonuSample(this MauiAppBuilder builder)
    {
        builder.Services
            .AddSingleton<SampleDatabase>()
            .AddCustomerStore()
            .AddOrderStore()
            .AddProductStore()
            .AddSingleton<IEntityFlowErrorHandler, SampleErrorHandler>()
            .AddSingleton<IListFilterStore, PreferencesListFilterStore>()
            .AddUseCases();

        return builder
            .UseHonuNavigation(options => options.UseShell().AddInterceptor<PageSourceInterceptor>())
            .UseHonuToolbar()
            .UseHonuPopups()
            .UseHonuWizard()
            .UseHonuEntityFlow(ConfigureEntityFlow)
            .UseHonuEntityFlowEntityFramework<ProductContext>()
            .ConfigureFonts(fonts => fonts
                .AddFont("OpenSans-Regular.ttf", "OpenSansRegular")
                .AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold"));
    }

    /// <summary>
    /// Adds a use case to the menu.
    /// </summary>
    private static IServiceCollection AddUseCase<TUseCase>(this IServiceCollection services)
        where TUseCase : class, IUseCase
        => services.AddSingleton<IUseCase, TUseCase>();

    private static void ConfigureEntityFlow(EntityFlowOptions options)
    {
        options.AddProvider<CustomerWorkflowProvider>();
        options.AddProvider<OrderWorkflowProvider>();
        options.AddProvider<ProductWorkflowProvider>();

        options.AddToolbarItemEnabled = true;
        options.PageSize = 20;

        options.Filter.Icon = "filter.png";
        options.Filter.ActiveIcon = "filter_active.png";
        options.Texts.SortTitle = "Sort by";
    }

    private static IServiceCollection AddUseCases(this IServiceCollection services)
        => services
            .AddTransient<UseCasesViewModel>()
            .AddTransient<UseCasesPage>()
            .AddUseCase<CustomersUseCase>()
            .AddUseCase<ActiveCustomersUseCase>()
            .AddUseCase<CustomerDirectoryUseCase>()
            .AddUseCase<PickCustomersUseCase>()
            .AddUseCase<OrdersUseCase>()
            .AddUseCase<CustomerOrdersUseCase>()
            .AddUseCase<ProductsUseCase>()
            .AddUseCase<NewCustomerUseCase>()
            .AddUseCase<NewOrderUseCase>()
            .AddUseCase<NewProductUseCase>()
            .AddUseCase<RatingUseCase>()
            .AddUseCase<GuardedNoteUseCase>()
            .AddUseCase<ReplacePageUseCase>()
            .AddUseCase<LifecycleUseCase>()
            .AddUseCase<RouteUseCase>()
            .AddUseCase<RatingDialogUseCase>()
            .AddUseCase<WaitFormUseCase>()
            .AddUseCase<ToolbarUseCase>()
            .AddUseCase<OrderWizardUseCase>();
}
