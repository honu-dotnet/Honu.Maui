using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Honu.Maui.Navigation;

namespace Honu.Maui.Sample;

/// <summary>
/// Shown after a new product was saved. An ordinary view model: pages outside EntityFlow need no base class.
/// </summary>
public sealed class ProductLabelViewModel(Product product, INavigationService navigation)
{
    public Product Product => product;

    public ICommand DoneCommand { get; } = new AsyncRelayCommand(() => navigation.PopAsync());
}
