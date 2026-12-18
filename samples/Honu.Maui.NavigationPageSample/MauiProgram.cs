using Honu.Maui.EntityFlow;
using Microsoft.Extensions.Logging;

namespace Honu.Maui.NavigationPageSample;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseHonuNavigation(options => options.UseNavigationPage())
            .UseHonuToolbar()
            .UseHonuEntityFlow(options =>
            {
                options.AddProvider<ContactWorkflowProvider>();
                options.AddToolbarItemEnabled = true;
            });

        builder.Services
            .AddSingleton<IEntityStore<Contact>, ContactStore>()
            .AddSingleton<IEntityFlowErrorHandler, AlertErrorHandler>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
