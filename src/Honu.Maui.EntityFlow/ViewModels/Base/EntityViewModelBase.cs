using System.Runtime.ExceptionServices;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Honu.Maui.Navigation;
using Microsoft.Extensions.Logging;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// Base of the EntityFlow view models. The first <c>Appearing</c> initialises the view model, later ones
/// only when <see cref="ShouldReInitializeOnAppearing"/> is true. Errors go to <see cref="IEntityFlowErrorHandler"/>
/// when one is registered and propagate otherwise.
/// </summary>
public abstract class EntityViewModelBase : ObservableObject, IPageLifecycleAware
{
    private bool _isLoading;
    private bool _isBusy;

    /// <summary>
    /// Creates the view model.
    /// </summary>
    protected EntityViewModelBase(EntityFlowContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        Context = context;
        Logger = context.CreateLogger(GetType());
        ReloadViewCommand = new AsyncRelayCommand(RefreshViewAsync);
    }

    /// <summary>
    /// EntityFlow services.
    /// </summary>
    public EntityFlowContext Context { get; }

    /// <summary>
    /// Workflow transitions.
    /// </summary>
    protected IEntityFlowNavigator Navigator => Context.Navigator;

    /// <summary>
    /// Logger of the concrete view model type.
    /// </summary>
    protected ILogger Logger { get; }

    /// <summary>
    /// Cancelled when the page is destroyed.
    /// </summary>
    public CancellationTokenSource LifeTimeCts { get; } = new();

    /// <summary>
    /// True while <see cref="InitializeAsync"/> runs.
    /// </summary>
    public bool IsLoading
    {
        get => _isLoading;
        protected set => SetProperty(ref _isLoading, value);
    }

    /// <summary>
    /// True while a long operation (loading items, saving) runs.
    /// </summary>
    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    /// <summary>
    /// True after the first <c>Appearing</c>.
    /// </summary>
    public bool HasAppearedBefore { get; private set; }

    /// <summary>
    /// True after a successful initialisation.
    /// </summary>
    public bool IsInitialized { get; private set; }

    /// <summary>
    /// Re-initialise on every <c>Appearing</c> after the first one. Default true.
    /// </summary>
    public bool ShouldReInitializeOnAppearing { get; protected set; } = true;

    /// <summary>
    /// Re-runs the initialisation.
    /// </summary>
    public IAsyncRelayCommand ReloadViewCommand { get; }

    /// <summary>
    /// Raised on the first <c>Appearing</c>, before initialisation.
    /// </summary>
    public event EventHandler? FirstAppearing;

    /// <summary>
    /// Raised on every <c>Appearing</c>, after initialisation.
    /// </summary>
    public event EventHandler? Appearing;

    /// <summary>
    /// Raised after <c>Appearing</c> once the page is shown.
    /// </summary>
    public event EventHandler? Appeared;

    /// <summary>
    /// Raised on <c>Disappearing</c>.
    /// </summary>
    public event EventHandler? Disappearing;

    /// <summary>
    /// Raised on <c>Loaded</c>.
    /// </summary>
    public event EventHandler? Loaded;

    /// <summary>
    /// Raised on <c>Unloaded</c>.
    /// </summary>
    public event EventHandler? Unloaded;

    /// <summary>
    /// Raised once when the page has left the navigation stack for good.
    /// </summary>
    public event EventHandler? Destroyed;

    /// <inheritdoc />
    public virtual async Task OnAppearingAsync()
    {
        if (!HasAppearedBefore)
        {
            HasAppearedBefore = true;
            FirstAppearing?.Invoke(this, EventArgs.Empty);
            await InitializeAsync().ConfigureAwait(true);
        }
        else if (ShouldReInitializeOnAppearing)
        {
            await InitializeAsync().ConfigureAwait(true);
        }

        Appearing?.Invoke(this, EventArgs.Empty);
    }

    /// <inheritdoc />
    public virtual Task OnAppearedAsync()
    {
        Appeared?.Invoke(this, EventArgs.Empty);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public virtual Task OnDisappearingAsync()
    {
        Disappearing?.Invoke(this, EventArgs.Empty);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public virtual Task OnLoadedAsync()
    {
        Loaded?.Invoke(this, EventArgs.Empty);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public virtual Task OnUnloadedAsync()
    {
        Unloaded?.Invoke(this, EventArgs.Empty);
        return Task.CompletedTask;
    }

    /// <inheritdoc />
    public async Task OnDestroyedAsync()
    {
        await LifeTimeCts.CancelAsync().ConfigureAwait(true);
        Destroyed?.Invoke(this, EventArgs.Empty);

        try
        {
            await OnDestroyedCoreAsync().ConfigureAwait(true);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Cleanup of {ViewModel} failed.", GetType().Name);
        }

        // LifeTimeCts is cancelled, not disposed: a command bound to the page may still run after destruction
        // and read Token, which throws on a disposed source. A source without a timer holds nothing to release.
    }

    /// <summary>
    /// Re-runs the initialisation.
    /// </summary>
    public virtual Task RefreshViewAsync() => InitializeAsync();

    /// <summary>
    /// Runs the initialisation hooks in order.
    /// </summary>
    protected async Task InitializeAsync()
    {
        IsLoading = true;

        try
        {
            OnBeforeInitialize();
            OnInitialize();
            await OnInitializeAsync(LifeTimeCts.Token).ConfigureAwait(true);
            OnInitializeFinished();
            IsInitialized = true;
            OnAfterInitialize(true);
        }
        catch (OperationCanceledException) when (LifeTimeCts.IsCancellationRequested)
        {
            // The page was left while loading: nobody is waiting for the result or the error.
            OnAfterInitialize(false);
        }
        catch (Exception ex)
        {
            OnAfterInitialize(false);
            await OnInitFailureAsync(ex).ConfigureAwait(true);
        }
        finally
        {
            IsLoading = false;
            AllPropertiesChanged();
        }
    }

    /// <summary>
    /// Before initialisation.
    /// </summary>
    protected virtual void OnBeforeInitialize()
    {
    }

    /// <summary>
    /// Synchronous initialisation.
    /// </summary>
    protected virtual void OnInitialize()
    {
    }

    /// <summary>
    /// Asynchronous initialisation (data loading).
    /// </summary>
    protected virtual Task OnInitializeAsync(CancellationToken cancellationToken) => Task.CompletedTask;

    /// <summary>
    /// After a successful initialisation, before <see cref="IsInitialized"/> is set.
    /// </summary>
    protected virtual void OnInitializeFinished()
    {
    }

    /// <summary>
    /// After initialisation; <paramref name="success"/> tells whether it succeeded.
    /// </summary>
    protected virtual void OnAfterInitialize(bool success)
    {
    }

    /// <summary>
    /// Initialisation failed; default routes to <see cref="HandleErrorAsync"/>.
    /// </summary>
    protected virtual Task OnInitFailureAsync(Exception exception)
    {
        Logger.LogError(exception, "Initialisation of {ViewModel} failed.", GetType().Name);
        return HandleErrorAsync(exception);
    }

    /// <summary>
    /// Passes <paramref name="exception"/> to the error handler, or rethrows it when none is registered.
    /// </summary>
    protected async Task HandleErrorAsync(Exception exception)
    {
        if (Context.ErrorHandler is { } handler)
        {
            await handler.HandleAsync(exception, Context.Navigation.CurrentPage).ConfigureAwait(true);
            return;
        }

        ExceptionDispatchInfo.Capture(exception).Throw();
    }

    /// <summary>
    /// Raises <c>PropertyChanged</c> for all properties.
    /// </summary>
    protected void AllPropertiesChanged() => OnPropertyChanged(string.Empty);

    /// <summary>
    /// Releases resources once the page is destroyed.
    /// </summary>
    protected virtual ValueTask OnDestroyedCoreAsync() => ValueTask.CompletedTask;

    /// <summary>
    /// Disposes <paramref name="resource"/> when it is disposable.
    /// </summary>
    protected static async ValueTask DisposeIfNeededAsync(object? resource)
    {
        switch (resource)
        {
            case IAsyncDisposable asyncDisposable:
                await asyncDisposable.DisposeAsync().ConfigureAwait(true);
                break;
            case IDisposable disposable:
                disposable.Dispose();
                break;
        }
    }
}
