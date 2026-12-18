using Honu.Maui.Navigation;

namespace Honu.Maui.Tests;

internal sealed class AnswerViewModel : IAcceptsNavigationResult<int>
{
    public INavigationResultHandle<int>? Handle { get; private set; }

    public void SetResultHandle(INavigationResultHandle<int> handle) => Handle = handle;
}
