using System.Runtime.CompilerServices;

namespace Honu.Maui.Toolbar;

/// <summary>
/// Definitions per page, kept with the page rather than in the view model.
/// </summary>
internal static class PageToolbarStore
{
    private static readonly ConditionalWeakTable<Page, List<ToolbarItemDefinition>> Definitions = new();

    public static IReadOnlyList<ToolbarItemDefinition> Get(Page page)
    {
        if (!Definitions.TryGetValue(page, out var list))
        {
            return [];
        }

        lock (list)
        {
            return list.ToArray();
        }
    }

    public static void Set(Page page, ToolbarItemDefinition definition)
    {
        var list = Definitions.GetValue(page, _ => []);
        lock (list)
        {
            var index = list.FindIndex(d => d.Identifier == definition.Identifier);
            if (index >= 0)
            {
                list[index] = definition;
            }
            else
            {
                list.Add(definition);
            }
        }
    }

    public static bool Remove(Page page, string identifier)
    {
        if (!Definitions.TryGetValue(page, out var list))
        {
            return false;
        }

        lock (list)
        {
            return list.RemoveAll(d => d.Identifier == identifier) > 0;
        }
    }
}
