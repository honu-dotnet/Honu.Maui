namespace Honu.Maui.EntityFlow;

/// <summary>
/// Configuration of Honu.Maui.EntityFlow, passed to <c>UseHonuEntityFlow</c>.
/// </summary>
public class EntityFlowOptions
{
    private readonly List<Type> _providerTypes = [];

    /// <summary>
    /// Provider types registered through <see cref="AddProvider{TProvider}"/>.
    /// </summary>
    public IReadOnlyList<Type> ProviderTypes => _providerTypes;

    /// <summary>
    /// Items per list page. Default 15.
    /// </summary>
    public int PageSize { get; set; } = 15;

    /// <summary>
    /// Ask before leaving an edit page with unsaved changes. Default true.
    /// </summary>
    public bool ConfirmDiscardChanges { get; set; } = true;

    /// <summary>
    /// Save under the wait form when one is registered (<c>UseHonuPopups</c>). Default true; one edit page can decide
    /// for itself in <see cref="EntityEditViewModel{TEntity}.ShowWaitFormOnSave"/>.
    /// </summary>
    public bool ShowWaitFormOnSave { get; set; } = true;

    /// <summary>
    /// Show an Add item in the list toolbar. Default false.
    /// </summary>
    public bool AddToolbarItemEnabled { get; set; }

    /// <summary>
    /// Extra part of stored filter keys, e.g. the current user id.
    /// </summary>
    public Func<string?>? FilterStoreScope { get; set; }

    /// <summary>
    /// User-facing texts.
    /// </summary>
    public EntityFlowTexts Texts { get; } = new();

    /// <summary>
    /// Filter item.
    /// </summary>
    public EntityFlowToolbarItemOptions Filter { get; } = new("Filter", "Honu.EntityFlow.Filter");

    /// <summary>
    /// Sort item.
    /// </summary>
    public EntityFlowToolbarItemOptions Sort { get; } = new("Sort", "Honu.EntityFlow.Sort");

    /// <summary>
    /// Add item.
    /// </summary>
    public EntityFlowToolbarItemOptions Add { get; } = new("Add", "Honu.EntityFlow.Add");

    /// <summary>
    /// Edit item.
    /// </summary>
    public EntityFlowToolbarItemOptions Edit { get; } = new("Edit", "Honu.EntityFlow.Edit");

    /// <summary>
    /// Save item.
    /// </summary>
    public EntityFlowToolbarItemOptions Save { get; } = new("Save", "Honu.EntityFlow.Save");

    /// <summary>
    /// Confirm item of select mode.
    /// </summary>
    public EntityFlowToolbarItemOptions Confirm { get; } = new("Confirm", "Honu.EntityFlow.Confirm");

    /// <summary>
    /// Registers a workflow provider type as a singleton.
    /// </summary>
    public EntityFlowOptions AddProvider<TProvider>()
        where TProvider : class, IEntityWorkflowProvider
    {
        _providerTypes.Add(typeof(TProvider));
        return this;
    }
}
