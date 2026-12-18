using System.Windows.Input;
using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class OwnSupplierDetailViewModel(Supplier entity) : IEntityDetailViewModel
{
    public bool IsEditable => true;

    public ICommand EditCommand { get; } = new Command(() => { });

    public IModelEntity? Entity => entity;
}
