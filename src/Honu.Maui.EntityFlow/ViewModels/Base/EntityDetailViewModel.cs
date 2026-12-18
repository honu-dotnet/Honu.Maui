using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.Logging;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// Read-only detail of <typeparamref name="TEntity"/>. Every view model loads the entity in its own
/// session of <see cref="IEntityStore{TEntity}"/>.
/// </summary>
public abstract class EntityDetailViewModel<TEntity> : EntityViewModelBase, IEntityDetailViewModel
    where TEntity : class, IModelEntity
{
    private TEntity _modelInstance;
    private bool _isEditable = true;
    private DateTimeOffset? _cachedAt;

    /// <summary>
    /// Creates the detail view model.
    /// </summary>
    protected EntityDetailViewModel(IEntityStore<TEntity> store, EntityFlowContext context, TEntity entity)
        : base(context)
    {
        ArgumentNullException.ThrowIfNull(store);
        ArgumentNullException.ThrowIfNull(entity);
        Store = store;
        _modelInstance = entity;
        ShouldReInitializeOnAppearing = false;
        EditCommand = new AsyncRelayCommand(EditCommandHandler);
    }

    /// <summary>
    /// Data access.
    /// </summary>
    public IEntityStore<TEntity> Store { get; }

    /// <summary>
    /// The session holding <see cref="ModelInstance"/>; null before initialisation.
    /// </summary>
    public IEntityEditSession<TEntity>? Session { get; private set; }

    /// <summary>
    /// The entity shown.
    /// </summary>
    public TEntity ModelInstance
    {
        get => _modelInstance;
        private set => SetProperty(ref _modelInstance, value);
    }

    /// <inheritdoc />
    public IModelEntity? Entity => ModelInstance;

    /// <inheritdoc />
    public bool IsEditable
    {
        get => _isEditable;
        set => SetProperty(ref _isEditable, value);
    }

    /// <summary>
    /// When the entity shown is an offline copy (see <see cref="IEntityCache"/>), when that copy was stored;
    /// null when it was loaded from the data source. Bind a "shown offline" notice to <see cref="IsOfflineCopy"/>.
    /// </summary>
    public DateTimeOffset? CachedAt
    {
        get => _cachedAt;
        private set
        {
            if (SetProperty(ref _cachedAt, value))
            {
                OnPropertyChanged(nameof(IsOfflineCopy));
            }
        }
    }

    /// <summary>
    /// Whether the entity shown is an offline copy; it cannot be edited then.
    /// </summary>
    public bool IsOfflineCopy => CachedAt is not null;

    /// <inheritdoc />
    public ICommand EditCommand { get; }

    /// <inheritdoc />
    protected override async Task OnInitializeAsync(CancellationToken cancellationToken)
    {
        if (Session is null)
        {
            Session = await Store.BeginEditAsync(new EditContext<TEntity>(ModelInstance, false), cancellationToken).ConfigureAwait(true);
            CachedAt = (Session as ICachedEntitySession)?.CachedAt;
            if (IsOfflineCopy)
            {
                IsEditable = false;
            }

            UpdateModelInstance(Session.Entity);
        }
    }

    /// <summary>
    /// Replaces the entity shown.
    /// </summary>
    protected virtual void UpdateModelInstance(TEntity modelInstance) => ModelInstance = modelInstance;

    /// <summary>
    /// Opens the edit page of <see cref="ModelInstance"/>.
    /// </summary>
    public virtual async Task EditCommandHandler()
    {
        if (!IsEditable || Context.Navigation.IsNavigating)
        {
            return;
        }

        try
        {
            await Navigator.OpenEditAsync(ModelInstance).ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Opening the edit page of {Entity} failed.", typeof(TEntity).Name);
            await HandleErrorAsync(ex).ConfigureAwait(true);
        }
    }

    /// <inheritdoc />
    protected override async ValueTask OnDestroyedCoreAsync()
    {
        if (Session is not null)
        {
            await Session.DisposeAsync().ConfigureAwait(true);
            Session = null;
        }

        await DisposeIfNeededAsync(Store).ConfigureAwait(true);
    }
}
