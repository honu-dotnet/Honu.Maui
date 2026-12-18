using CommunityToolkit.Mvvm.Input;
using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class OwnSupplierEditViewModel : IEntityEditViewModel
{
    public bool IsEditable => true;

    public bool IsChangedRecord => false;

    public IAsyncRelayCommand SaveCommand { get; } = new AsyncRelayCommand(() => Task.CompletedTask);

    public ValueTask<bool> CanLeaveAsync() => ValueTask.FromResult(true);
}
