using System.ComponentModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// Edit page of <typeparamref name="TEntity"/>, new or existing, with the save pipeline:
/// <see cref="OnSaveCommand"/> → <see cref="OnBeforeSave"/> → (when <see cref="IsModelEditable"/>)
/// <see cref="ValidateModel"/> → <see cref="OnSaving"/> (<see cref="OnCustomSaving"/>, commit) →
/// <see cref="OnSaved"/> (<see cref="OnCustomSaved"/>, then <see cref="IEntityFlowNavigator.CompleteEditAsync{TEntity}"/>).
/// </summary>
public abstract class EntityEditViewModel<TEntity> : EntityViewModelBase, IEntityEditViewModel
    where TEntity : class, IModelEntity
{
    private static readonly HashSet<string> InfrastructureProperties =
    [
        nameof(IsBusy), nameof(IsLoading), nameof(IsChangedRecord), nameof(IsEditable), nameof(IsModelEditable),
        nameof(IsModelEditableReason), nameof(ModelInstance), nameof(Session), nameof(Entity),
    ];

    private TEntity? _modelInstance;
    private bool _isEditable;
    private bool _isModelEditable;
    private string _isModelEditableReason = string.Empty;
    private bool _isChangedRecord;

    /// <summary>
    /// Creates the edit view model.
    /// </summary>
    protected EntityEditViewModel(IEntityStore<TEntity> store, EntityFlowContext context, EditContext<TEntity> editContext)
        : base(context)
    {
        ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(editContext);
        Store = store;
        EditContext = editContext;
        ShouldReInitializeOnAppearing = false;
        SaveCommand = new AsyncRelayCommand(() => OnSaveCommand(ModelInstance));
        BeforeBackCommand = new RelayCommand(() => OnBeforeBackCommand(ModelInstance));
    }

    /// <summary>
    /// Data access.
    /// </summary>
    public IEntityStore<TEntity> Store { get; }

    /// <summary>
    /// What is edited.
    /// </summary>
    public EditContext<TEntity> EditContext { get; }

    /// <summary>
    /// The edit session; null before initialisation.
    /// </summary>
    public IEntityEditSession<TEntity>? Session { get; private set; }

    /// <summary>
    /// Raised once the session and <see cref="ModelInstance"/> are available.
    /// </summary>
    public event EventHandler? OnDataEditContextAvailable;

    /// <summary>
    /// The entity under edit.
    /// </summary>
    public TEntity? ModelInstance
    {
        get => _modelInstance;
        private set
        {
            if (_modelInstance is INotifyPropertyChanged oldNpc)
            {
                oldNpc.PropertyChanged -= ModelInstance_PropertyChanged;
            }

            SetProperty(ref _modelInstance, value);

            if (_modelInstance is INotifyPropertyChanged newNpc)
            {
                newNpc.PropertyChanged += ModelInstance_PropertyChanged;
            }
        }
    }

    /// <summary>
    /// The entity under edit, untyped.
    /// </summary>
    public IModelEntity? Entity => ModelInstance;

    /// <summary>
    /// Names of properties changed since initialisation.
    /// </summary>
    public IList<string> ChangedProperties { get; } = [];

    /// <inheritdoc />
    public bool IsEditable
    {
        get => _isEditable;
        protected set => SetProperty(ref _isEditable, value);
    }

    /// <summary>
    /// Whether the model may be saved; from <see cref="GetModelEditableState"/>.
    /// </summary>
    public bool IsModelEditable
    {
        get => _isModelEditable;
        protected set => SetProperty(ref _isModelEditable, value);
    }

    /// <summary>
    /// Why the model is not editable.
    /// </summary>
    public string IsModelEditableReason
    {
        get => _isModelEditableReason;
        protected set => SetProperty(ref _isModelEditableReason, value);
    }

    /// <inheritdoc />
    public bool IsChangedRecord
    {
        get => _isChangedRecord;
        set => SetProperty(ref _isChangedRecord, value);
    }

    /// <inheritdoc />
    public IAsyncRelayCommand SaveCommand { get; }

    /// <summary>
    /// Bound to a custom back action; also invoked when the user leaves the page, after the discard question.
    /// </summary>
    public ICommand BeforeBackCommand { get; }

    /// <summary>
    /// Whether <see cref="OnSaving"/> runs under the wait form, when one is registered. Override with <c>false</c> when the
    /// saving navigates or shows its own progress. Default <see cref="EntityFlowOptions.ShowWaitFormOnSave"/>.
    /// </summary>
    protected virtual bool ShowWaitFormOnSave => Context.Options.ShowWaitFormOnSave;

    /// <inheritdoc />
    protected override void OnBeforeInitialize()
    {
        var (isEditable, reason) = GetModelEditableState();
        IsModelEditable = isEditable;
        IsModelEditableReason = reason;
        IsEditable = IsModelEditable;
    }

    /// <inheritdoc />
    protected override async Task OnInitializeAsync(CancellationToken cancellationToken)
    {
        if (Session is not null)
        {
            return;
        }

        Session = await Store.BeginEditAsync(EditContext, cancellationToken).ConfigureAwait(true);
        if (Session is ICachedEntitySession { CachedAt: not null })
        {
            IsModelEditable = false;
            IsModelEditableReason = Context.Options.Texts.OfflineCopyNotEditable;
            IsEditable = false;
        }

        ModelInstance = Session.Entity;
        OnDataEditContextAvailable?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc />
    protected override void OnAfterInitialize(bool success)
    {
        ChangedProperties.Clear();
        IsChangedRecord = false;
    }

    /// <summary>
    /// Editability of the model; default editable.
    /// </summary>
    public virtual (bool IsEditable, string Reason) GetModelEditableState() => (true, string.Empty);

    /// <summary>
    /// Called when the user leaves the page; not when they choose to keep editing.
    /// </summary>
    public virtual void OnBeforeBackCommand(TEntity? modelInstance)
    {
    }

    /// <summary>
    /// Runs the save pipeline.
    /// </summary>
    public virtual async Task<TEntity?> OnSaveCommand(TEntity? modelInstance)
    {
        if (modelInstance is null || Session is null)
        {
            return modelInstance;
        }

        try
        {
            var args = new HandledEventArgs();
            var isNewObject = Session.IsNew;

            modelInstance = await OnBeforeSave(args, modelInstance).ConfigureAwait(true);

            if (!args.Handled)
            {
                var saved = modelInstance;
                IsBusy = true;

                try
                {
                    if (IsModelEditable)
                    {
                        ValidateModel();
                        saved = await SaveWithWaitFormAsync(modelInstance).ConfigureAwait(true);
                    }
                }
                finally
                {
                    IsBusy = false;
                }

                await OnSaved(isNewObject, saved).ConfigureAwait(true);
            }
        }
        catch (Exception e)
        {
            Logger.LogError(e, "An error occurred during saving the record.");

            // The session may have saved already and hold a new instance. The page stays open, so it has to edit
            // that one; changes of the old instance would not be saved.
            if (Session is { } session && !ReferenceEquals(ModelInstance, session.Entity))
            {
                ModelInstance = session.Entity;
            }

            await OnSavingFailure(e).ConfigureAwait(true);
        }

        return modelInstance;
    }

    private Task<TEntity> SaveWithWaitFormAsync(TEntity modelInstance)
        => ShowWaitFormOnSave && Context.WaitForm is { } waitForm
            ? waitForm.RunAsync(Context.Options.Texts.Saving, () => OnSaving(modelInstance))
            : OnSaving(modelInstance);

    /// <summary>
    /// Validates the model; throw to stop saving.
    /// </summary>
    public virtual void ValidateModel()
    {
    }

    /// <summary>
    /// Lets the model be changed or replaced before saving; set <c>Handled</c> to stop.
    /// </summary>
    public virtual Task<TEntity> OnBeforeSave(HandledEventArgs args, TEntity modelInstance) => Task.FromResult(modelInstance);

    /// <summary>
    /// Saves the model; returns the saved entity.
    /// </summary>
    public virtual async Task<TEntity> OnSaving(TEntity modelInstance)
    {
        var args = new HandledEventArgs();
        await OnCustomSaving(modelInstance, args).ConfigureAwait(true);

        if (!args.Handled)
        {
            await Session!.SaveAsync(LifeTimeCts.Token).ConfigureAwait(true);
            return Session.Entity;
        }

        return modelInstance;
    }

    /// <summary>
    /// Custom saving; set <c>Handled</c> to skip the session commit.
    /// </summary>
    public virtual Task OnCustomSaving(TEntity modelInstance, HandledEventArgs args) => Task.CompletedTask;

    /// <summary>
    /// After saving; by default completes the edit flow.
    /// </summary>
    public virtual async Task OnSaved(bool isNewObject, TEntity savedEntity)
    {
        var args = new HandledEventArgs();
        await OnCustomSaved(savedEntity, args).ConfigureAwait(true);

        ChangedProperties.Clear();
        IsChangedRecord = false;

        if (!args.Handled)
        {
            await Navigator.CompleteEditAsync(new EntitySavedContext<TEntity>(savedEntity, isNewObject, EditContext)).ConfigureAwait(true);
        }
    }

    /// <summary>
    /// Custom post-save step; set <c>Handled</c> to skip the navigation.
    /// </summary>
    public virtual Task OnCustomSaved(TEntity modelInstance, HandledEventArgs args) => Task.CompletedTask;

    /// <summary>
    /// Saving failed; default routes to the error handler.
    /// </summary>
    public virtual Task OnSavingFailure(Exception e) => HandleErrorAsync(e);

    /// <inheritdoc />
    public virtual async ValueTask<bool> CanLeaveAsync()
    {
        if (IsChangedRecord && Context.Options.ConfirmDiscardChanges)
        {
            var texts = Context.Options.Texts;
            var discard = await Context.Dialogs
                .ConfirmAsync(texts.DiscardChangesTitle, texts.DiscardChangesMessage, texts.DiscardChangesAccept, texts.DiscardChangesCancel)
                .ConfigureAwait(true);

            if (!discard)
            {
                return false;
            }
        }

        OnBeforeBackCommand(ModelInstance);
        return true;
    }

    /// <inheritdoc />
    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);
        MarkChanged(e.PropertyName);
    }

    private void ModelInstance_PropertyChanged(object? sender, PropertyChangedEventArgs e) => MarkChanged(e.PropertyName);

    private void MarkChanged(string? propertyName)
    {
        if (!IsInitialized || IsLoading || string.IsNullOrWhiteSpace(propertyName) || InfrastructureProperties.Contains(propertyName))
        {
            return;
        }

        if (!ChangedProperties.Contains(propertyName))
        {
            ChangedProperties.Add(propertyName);
        }

        IsChangedRecord = true;
    }

    /// <inheritdoc />
    protected override async ValueTask OnDestroyedCoreAsync()
    {
        ModelInstance = null;

        if (Session is not null)
        {
            try
            {
                await Session.DiscardAsync().ConfigureAwait(true);
            }
            finally
            {
                await Session.DisposeAsync().ConfigureAwait(true);
                Session = null;
            }
        }

        await DisposeIfNeededAsync(Store).ConfigureAwait(true);
    }
}
