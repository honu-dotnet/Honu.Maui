using Honu.Maui.EntityFlow;

namespace Honu.Maui.NavigationPageSample;

/// <summary>
/// Shows the errors of EntityFlow view models, such as a failed validation, as an alert.
/// </summary>
public sealed class AlertErrorHandler : IEntityFlowErrorHandler
{
    public async ValueTask HandleAsync(Exception exception, Page? page)
    {
        if (page is not null)
        {
            await page.DisplayAlertAsync("Error", exception.Message, "OK").ConfigureAwait(true);
        }
    }
}
