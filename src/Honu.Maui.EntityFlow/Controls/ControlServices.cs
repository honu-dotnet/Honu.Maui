using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

namespace Honu.Maui.EntityFlow.Controls;

/// <summary>
/// How the controls reach EntityFlow services and report errors.
/// </summary>
internal static class ControlServices
{
    /// <summary>
    /// The app's services: the override (tests), the element's handler, or the application's.
    /// </summary>
    public static IServiceProvider? Resolve(Element element, IServiceProvider? overrideServices)
        => overrideServices
        ?? element.Handler?.MauiContext?.Services
        ?? Application.Current?.Handler?.MauiContext?.Services;

    /// <summary>
    /// Runs <paramref name="command"/>, awaiting it when it is asynchronous.
    /// </summary>
    public static async Task ExecuteAsync(ICommand command, object? parameter)
    {
        if (command is IAsyncRelayCommand asyncCommand)
        {
            if (asyncCommand.CanExecute(parameter))
            {
                await asyncCommand.ExecuteAsync(parameter).ConfigureAwait(true);
            }

            return;
        }

        if (command.CanExecute(parameter))
        {
            command.Execute(parameter);
        }
    }

    /// <summary>
    /// Passes <paramref name="exception"/> to the app's <see cref="IEntityFlowErrorHandler"/>. Without one it is
    /// logged: a tap must not crash the app.
    /// </summary>
    public static async Task ReportAsync(Element element, IServiceProvider? services, Exception exception)
    {
        var context = services?.GetService<EntityFlowContext>();

        if (context?.ErrorHandler is { } handler)
        {
            await handler.HandleAsync(exception, context.Navigation.CurrentPage).ConfigureAwait(true);
            return;
        }

        if (context is not null)
        {
            context.CreateLogger(element.GetType()).LogError(exception, "{Control} failed.", element.GetType().Name);
        }
        else
        {
            System.Diagnostics.Debug.WriteLine($"{element.GetType().Name} failed: {exception}");
        }
    }
}
