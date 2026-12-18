namespace Honu.Maui.EntityFlow;

/// <summary>
/// An entity EntityFlow can work with - XPO, EF, OData or anything else. <see cref="System.ComponentModel.INotifyPropertyChanged"/>
/// is not required; when the entity implements it, edit view models use it for change tracking.
/// </summary>
public interface IModelEntity
{
    /// <summary>
    /// True while the entity has not been saved yet.
    /// </summary>
    bool IsNewObject { get; }
}
