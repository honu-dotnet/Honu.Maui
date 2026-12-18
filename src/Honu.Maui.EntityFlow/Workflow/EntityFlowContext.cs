using Honu.Maui.Navigation;
using Honu.Maui.Popups;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Honu.Maui.EntityFlow;

/// <summary>
/// The EntityFlow services a view model needs, bundled so base view model constructors stay short:
/// <c>new CustomerListViewModel(store, context)</c>. Registered by <c>UseHonuEntityFlow</c>.
/// </summary>
public sealed class EntityFlowContext
{
    private readonly ILoggerFactory? _loggerFactory;

    /// <summary>
    /// Creates the context.
    /// </summary>
    public EntityFlowContext(
        IEntityFlowNavigator navigator,
        INavigationService navigation,
        IEntityFlowDialogService dialogs,
        IListFilterStore filterStore,
        EntityFlowOptions options,
        ILoggerFactory? loggerFactory = null,
        IEntityFlowErrorHandler? errorHandler = null,
        IWaitForm? waitForm = null)
    {
        Navigator = navigator;
        Navigation = navigation;
        Dialogs = dialogs;
        FilterStore = filterStore;
        Options = options;
        ErrorHandler = errorHandler;
        WaitForm = waitForm;
        _loggerFactory = loggerFactory;
    }

    /// <summary>
    /// Workflow transitions.
    /// </summary>
    public IEntityFlowNavigator Navigator { get; }

    /// <summary>
    /// Plain navigation.
    /// </summary>
    public INavigationService Navigation { get; }

    /// <summary>
    /// User questions.
    /// </summary>
    public IEntityFlowDialogService Dialogs { get; }

    /// <summary>
    /// Stored list filters.
    /// </summary>
    public IListFilterStore FilterStore { get; }

    /// <summary>
    /// EntityFlow options.
    /// </summary>
    public EntityFlowOptions Options { get; }

    /// <summary>
    /// The app's error handler, if registered.
    /// </summary>
    public IEntityFlowErrorHandler? ErrorHandler { get; }

    /// <summary>
    /// The wait form, if registered (<c>UseHonuPopups</c>).
    /// </summary>
    public IWaitForm? WaitForm { get; }

    /// <summary>
    /// Creates a logger for <paramref name="type"/>.
    /// </summary>
    public ILogger CreateLogger(Type type) => _loggerFactory?.CreateLogger(type) ?? NullLogger.Instance;
}
