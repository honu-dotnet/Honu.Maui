using System.ComponentModel.DataAnnotations;
using Honu.Maui.EntityFlow;

namespace Honu.Maui.Sample;

/// <summary>
/// Shows the errors of EntityFlow view models (loading, validation, saving) as an alert.
/// </summary>
public sealed class SampleErrorHandler : IEntityFlowErrorHandler
{
    public async ValueTask HandleAsync(Exception exception, Page? page)
    {
        if (page is null)
        {
            return;
        }

        var title = exception is ValidationException ? "Cannot save" : "Error";
        await page.DisplayAlertAsync(title, exception.Message, "OK").ConfigureAwait(true);
    }
}
