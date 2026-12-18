using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;

namespace Honu.Maui.Sample;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .UseHonuSample();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
