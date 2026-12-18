using System.ComponentModel;
using Honu.Maui.EntityFlow;

namespace Honu.Maui.Tests;

public sealed class CustomerEditViewModel(IEntityStore<Customer> store, EntityFlowContext context, EditContext<Customer> editContext)
    : EntityEditViewModel<Customer>(store, context, editContext)
{
    public bool FailValidation { get; set; }

    public bool FailAfterSave { get; set; }

    public bool HidesWaitForm { get; set; }

    public int BeforeBackCount { get; private set; }

    protected override bool ShowWaitFormOnSave => !HidesWaitForm && base.ShowWaitFormOnSave;

    public override void ValidateModel()
    {
        if (FailValidation)
        {
            throw new InvalidOperationException("invalid");
        }
    }

    public override void OnBeforeBackCommand(Customer? modelInstance) => BeforeBackCount++;

    public override Task OnCustomSaved(Customer modelInstance, HandledEventArgs args)
        => FailAfterSave ? throw new InvalidOperationException("after save") : base.OnCustomSaved(modelInstance, args);
}
