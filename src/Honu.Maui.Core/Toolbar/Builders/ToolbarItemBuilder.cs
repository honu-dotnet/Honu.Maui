using System.Diagnostics.CodeAnalysis;
using System.Windows.Input;

namespace Honu.Maui.Toolbar;

/// <summary>
/// Fluent builder for one toolbar item of a page, started by <see cref="PageToolbarExtensions.CreateToolbarItem"/>
/// and finished by <see cref="Register"/>.
/// </summary>
public sealed class ToolbarItemBuilder
{
    private readonly Dictionary<BindableProperty, Func<BindingBase>> _bindings = [];
    private string? _text;
    private ImageSource? _icon;
    private Func<object?, ImageSource?>? _iconEvaluator;
    private Func<object?, bool>? _visibilityEvaluator;
    private ICommand? _command;
    private Func<object?, Task>? _contextCommand;
    private int _priority;
    private ToolbarItemOrder _order = ToolbarItemOrder.Default;
    private string? _automationId;

    internal ToolbarItemBuilder(Page page, string identifier)
    {
        Page = page;
        Identifier = identifier;
    }

    /// <summary>
    /// The page the item belongs to.
    /// </summary>
    public Page Page { get; }

    /// <summary>
    /// The item's stable identifier.
    /// </summary>
    public string Identifier { get; }

    /// <summary>
    /// Sets the caption.
    /// </summary>
    public ToolbarItemBuilder UseText(string? text)
    {
        _text = text;
        return this;
    }

    /// <summary>
    /// Sets a static icon.
    /// </summary>
    public ToolbarItemBuilder UseIcon(ImageSource? icon)
    {
        _icon = icon;
        return this;
    }

    /// <summary>
    /// Computes the icon from the binding context; skipped when the context is not a <typeparamref name="TContext"/>.
    /// </summary>
    public ToolbarItemBuilder UseIconEvaluator<TContext>(Func<TContext, ImageSource?> evaluator)
    {
        ArgumentNullException.ThrowIfNull(evaluator);
        _iconEvaluator = context => context is TContext typed ? evaluator(typed) : _icon;
        return this;
    }

    /// <summary>
    /// Shows the item only while <paramref name="evaluator"/> returns true; hidden when the context is not a <typeparamref name="TContext"/>.
    /// </summary>
    public ToolbarItemBuilder UseVisibilityEvaluator<TContext>(Func<TContext, bool> evaluator)
    {
        ArgumentNullException.ThrowIfNull(evaluator);
        _visibilityEvaluator = context => context is TContext typed && evaluator(typed);
        return this;
    }

    /// <summary>
    /// Sets the command.
    /// </summary>
    public ToolbarItemBuilder UseCommand(ICommand command)
    {
        _command = command;
        _contextCommand = null;
        return this;
    }

    /// <summary>
    /// Executes <paramref name="execute"/> against the binding context at tap time; does nothing when it is not a <typeparamref name="TContext"/>.
    /// </summary>
    public ToolbarItemBuilder UseCommand<TContext>(Func<TContext, Task> execute)
    {
        ArgumentNullException.ThrowIfNull(execute);
        _command = null;
        _contextCommand = context => context is TContext typed ? execute(typed) : Task.CompletedTask;
        return this;
    }

    /// <summary>
    /// Sets the platform ordering hint.
    /// </summary>
    public ToolbarItemBuilder UsePriority(int priority)
    {
        _priority = priority;
        return this;
    }

    /// <summary>
    /// Primary or secondary placement.
    /// </summary>
    public ToolbarItemBuilder UseOrder(ToolbarItemOrder order)
    {
        _order = order;
        return this;
    }

    /// <summary>
    /// Sets the automation id.
    /// </summary>
    public ToolbarItemBuilder UseAutomationId(string automationId)
    {
        _automationId = automationId;
        return this;
    }

    /// <summary>
    /// Binds <paramref name="property"/> of the created item with a binding from <paramref name="createBinding"/>, which
    /// is called for every rebuild of the toolbar and has to return a new binding. A compiled binding is safe for
    /// trimming and NativeAOT.
    /// </summary>
    /// <example>
    /// <code>
    /// .UseBinding(MenuItem.TextProperty, () => Binding.Create(static (CustomerViewModel vm) => vm.ToggleText))
    /// </code>
    /// </example>
    public ToolbarItemBuilder UseBinding(BindableProperty property, Func<BindingBase> createBinding)
    {
        ArgumentNullException.ThrowIfNull(property);
        ArgumentNullException.ThrowIfNull(createBinding);
        _bindings[property] = createBinding;
        return this;
    }

    /// <summary>
    /// Binds <paramref name="property"/> of the created item to <paramref name="path"/> on the binding context.
    /// </summary>
    [RequiresUnreferencedCode("The path is resolved by reflection. Use the overload that takes a factory, with Binding.Create.")]
    public ToolbarItemBuilder UseBinding(BindableProperty property, string path)
    {
        ArgumentNullException.ThrowIfNull(property);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        _bindings[property] = () => new Binding(path);
        return this;
    }

    /// <summary>
    /// Stores the definition with the page (replacing one with the same identifier) and makes sure the
    /// page's toolbar follows it.
    /// </summary>
    public ToolbarItemDefinition Register()
    {
        var definition = new ToolbarItemDefinition(Identifier)
        {
            Text = _text,
            Icon = _icon,
            IconEvaluator = _iconEvaluator,
            VisibilityEvaluator = _visibilityEvaluator,
            Command = _command,
            ContextCommand = _contextCommand,
            Priority = _priority,
            Order = _order,
            AutomationId = _automationId,
            Bindings = new Dictionary<BindableProperty, Func<BindingBase>>(_bindings),
        };

        PageToolbarStore.Set(Page, definition);

        var controller = ToolbarController.GetOrCreate(Page);
        controller.Attach();
        controller.RequestRefresh();

        return definition;
    }
}
