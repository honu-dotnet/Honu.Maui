namespace Honu.Maui.EntityFlow;

/// <summary>
/// Thrown by <see cref="EntityFlowContractReport.ThrowIfInvalid"/>.
/// </summary>
public sealed class EntityFlowContractException : Exception
{
    /// <summary>
    /// Creates the exception from a report.
    /// </summary>
    public EntityFlowContractException(EntityFlowContractReport report)
        : base($"EntityFlow contract does not hold:{Environment.NewLine}{report}")
    {
        Report = report;
    }

    /// <summary>
    /// The failed report.
    /// </summary>
    public EntityFlowContractReport Report { get; }
}
