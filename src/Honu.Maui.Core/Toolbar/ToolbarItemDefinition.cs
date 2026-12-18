using System.Windows.Input;

namespace Honu.Maui.Toolbar;

/// <summary>
/// Declarative description of one toolbar item: identity, presentation, evaluators and command.
/// Turned into a <see cref="ToolbarItem"/> each time the page's toolbar is rebuilt.
/// </summary>
public sealed class ToolbarItemDefinition
{
    /// <summary>
    /// Creates a definition with a stable identifier.
    /// </summary>
    public ToolbarItemDefinition(string identifier)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(identifier);
        Identifier = identifier;
    }

    /// <summary>
    /// Stable identifier; registering another definition with it replaces this one.
    /// </summary>
    public string Identifier { get; }

    /// <summary>
    /// Caption; dropped when an icon is shown on a primary item.
    /// </summary>
    public string? Text { get; init; }

    /// <summary>
    /// Static icon.
    /// </summary>
    public ImageSource? Icon { get; init; }

    /// <summary>
    /// Icon computed from the binding context at rebuild time; wins over <see cref="Icon"/>.
    /// </summary>
    public Func<object?, ImageSource?>? IconEvaluator { get; init; }

    /// <summary>
    /// Visibility computed from the binding context; the item is shown only when it returns true.
    /// </summary>
    public Func<object?, bool>? VisibilityEvaluator { get; init; }

    /// <summary>
    /// Command executed by the item.
    /// </summary>
    public ICommand? Command { get; init; }

    /// <summary>
    /// Command executed against the page's binding context at the time of the tap.
    /// </summary>
    public Func<object?, Task>? ContextCommand { get; init; }

    /// <summary>
    /// Platform ordering hint.
    /// </summary>
    public int Priority { get; init; }

    /// <summary>
    /// Primary (toolbar) or secondary (overflow menu).
    /// </summary>
    public ToolbarItemOrder Order { get; init; } = ToolbarItemOrder.Default;

    /// <summary>
    /// Automation id for UI tests.
    /// </summary>
    public string? AutomationId { get; init; }

    /// <summary>
    /// Bindings applied to the created item, as bindable property → factory of the binding. The item is created again
    /// on every rebuild and a binding belongs to one item, so the factory has to return a new one each time.
    /// </summary>
    public IReadOnlyDictionary<BindableProperty, Func<BindingBase>> Bindings { get; init; } = new Dictionary<BindableProperty, Func<BindingBase>>();

    internal bool IsVisibleFor(object? context)
    {
        if (VisibilityEvaluator is null)
        {
            return true;
        }

        try
        {
            return VisibilityEvaluator(context);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Honu.Toolbar] Visibility evaluator of '{Identifier}' failed: {ex}");
            return false;
        }
    }

    internal ImageSource? ResolveIcon(object? context)
    {
        if (IconEvaluator is null)
        {
            return Icon;
        }

        try
        {
            return IconEvaluator(context);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[Honu.Toolbar] Icon evaluator of '{Identifier}' failed: {ex}");
            return Icon;
        }
    }

    internal ToolbarItem CreateItem(Page page)
    {
        var context = page.BindingContext;
        var icon = Order == ToolbarItemOrder.Secondary ? null : ResolveIcon(context);

        var item = new ToolbarItem
        {
            // An icon replaces the caption on primary items.
            Text = icon is null ? Text : null,
            IconImageSource = icon,
            Order = Order,
            Priority = Priority,
            Command = Command ?? CreateContextCommand(page),
        };

        if (!string.IsNullOrWhiteSpace(AutomationId))
        {
            item.AutomationId = AutomationId;
        }

        foreach (var binding in Bindings)
        {
            item.SetBinding(binding.Key, binding.Value());
        }

        ToolbarItemIdentity.SetIdentifier(item, Identifier);
        return item;
    }

    private Command? CreateContextCommand(Page page)
    {
        if (ContextCommand is null)
        {
            return null;
        }

        var execute = ContextCommand;
        return new Command(async () =>
        {
            try
            {
                await execute(page.BindingContext).ConfigureAwait(true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Honu.Toolbar] Command of '{Identifier}' failed: {ex}");
                throw;
            }
        });
    }
}
