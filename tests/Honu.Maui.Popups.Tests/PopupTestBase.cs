using Honu.Maui.Popups;
using Honu.Maui.Navigation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.Hosting;

namespace Honu.Maui.Tests;

/// <summary>
/// An app with one page and the registered popup services.
/// </summary>
public abstract class PopupTestBase
{
    private readonly IServiceProvider _services;

    protected PopupTestBase()
    {
        var builder = MauiApp.CreateBuilder(useDefaults: false);
        builder.UseHonuNavigation().UseHonuPopups(o => o.WaitFormDelay = TimeSpan.FromMilliseconds(50));
        _services = builder.Services.BuildServiceProvider();
        Application.Current = new SingleWindowApplication(new NavigationPage(Page));
    }

    protected ContentPage Page { get; } = new();

    protected IDialogService Dialogs => _services.GetRequiredService<IDialogService>();

    protected IWaitForm WaitForm => _services.GetRequiredService<IWaitForm>();

    protected INavigationService Navigation => _services.GetRequiredService<INavigationService>();

    protected int OpenPopups => Page.Navigation.ModalStack.Count;

    protected static async Task UntilAsync(Func<bool> condition)
    {
        for (var i = 0; !condition(); i++)
        {
            Assert.True(i < 200, "Timed out.");
            await Task.Delay(10);
        }
    }
}
