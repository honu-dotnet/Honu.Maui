namespace Honu.Maui.Sample;

/// <summary>
/// A group of use cases for a grouped <see cref="CollectionView"/>.
/// </summary>
public sealed class UseCaseSection(UseCaseGroup group, IEnumerable<IUseCase> useCases) : List<IUseCase>(useCases)
{
    public string Name => group.ToString();
}
