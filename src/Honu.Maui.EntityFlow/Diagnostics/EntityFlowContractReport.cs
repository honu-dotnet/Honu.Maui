namespace Honu.Maui.EntityFlow;

/// <summary>
/// Result of <see cref="EntityFlowContract.Verify"/>.
/// </summary>
public sealed class EntityFlowContractReport
{
    private readonly List<string> _problems = [];
    private readonly List<string> _skipped = [];

    /// <summary>
    /// What is wired wrong. Empty when the contract holds.
    /// </summary>
    public IReadOnlyList<string> Problems => _problems;

    /// <summary>
    /// What could not be checked, and why.
    /// </summary>
    public IReadOnlyList<string> Skipped => _skipped;

    /// <summary>
    /// True when there are no problems.
    /// </summary>
    public bool IsValid => _problems.Count == 0;

    /// <summary>
    /// Throws with every problem listed when the contract does not hold.
    /// </summary>
    public void ThrowIfInvalid()
    {
        if (!IsValid)
        {
            throw new EntityFlowContractException(this);
        }
    }

    /// <inheritdoc />
    public override string ToString()
    {
        var lines = new List<string>();
        lines.AddRange(_problems.Select(p => "- " + p));

        if (_skipped.Count > 0)
        {
            lines.Add("Not checked:");
            lines.AddRange(_skipped.Select(s => "- " + s));
        }

        return lines.Count == 0 ? "EntityFlow contract holds." : string.Join(Environment.NewLine, lines);
    }

    internal void Problem(string message) => _problems.Add(message);

    internal void Skip(string message) => _skipped.Add(message);
}
