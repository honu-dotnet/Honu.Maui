namespace Honu.Maui.EntityFlow;

/// <summary>
/// Optional app hook for errors raised inside EntityFlow view models (loading, saving, navigating).
/// Without a registered handler the exception propagates.
/// </summary>
public interface IEntityFlowErrorHandler
{
    /// <summary>
    /// Handles <paramref name="exception"/>; <paramref name="page"/> is the current page, if any.
    /// </summary>
    ValueTask HandleAsync(Exception exception, Page? page);
}
