namespace Honu.Maui.EntityFlow;

/// <summary>
/// Attached flow tag of the pages pushed by <see cref="EntityFlowNavigator"/>.
/// </summary>
public static class EntityFlowPage
{
    /// <summary>
    /// The attached flow id property.
    /// </summary>
    public static readonly BindableProperty FlowIdProperty =
        BindableProperty.CreateAttached("FlowId", typeof(Guid?), typeof(EntityFlowPage), null);

    /// <summary>
    /// Gets the flow id of <paramref name="page"/>.
    /// </summary>
    public static Guid? GetFlowId(Page page) => (Guid?)page.GetValue(FlowIdProperty);

    /// <summary>
    /// Sets the flow id of <paramref name="page"/>.
    /// </summary>
    public static void SetFlowId(Page page, Guid? flowId) => page.SetValue(FlowIdProperty, flowId);
}
