using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

/// <summary>
/// An entity without a provider (private, so contract tests scanning the assembly skip it).
/// </summary>
internal sealed class UnregisteredEntity : IModelEntity
{
    public bool IsNewObject => false;
}
