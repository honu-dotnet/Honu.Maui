namespace Honu.Maui.Sample;

/// <summary>
/// Orders dated before <see cref="ClosedBefore"/> are closed: the detail hides Edit and the edit page
/// refuses to save.
/// </summary>
internal static class OrderRules
{
    public static readonly DateTime ClosedBefore = new(2026, 3, 1);

    public static bool IsClosed(Order order) => !order.IsNewObject && order.Date < ClosedBefore;
}
