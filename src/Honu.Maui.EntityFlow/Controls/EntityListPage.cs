namespace Honu.Maui.EntityFlow.Controls;

/// <summary>
/// A list page: an <see cref="EntityListView"/> as content and the title bound to
/// <see cref="IEntityListViewModel.PageTitle"/>. The page in XAML needs only its
/// <see cref="ItemTemplate"/>:
/// <code>
/// &lt;honu:EntityListPage x:Class="App.CustomerListPage" ...&gt;
///     &lt;honu:EntityListPage.ItemTemplate&gt;&lt;DataTemplate&gt;...&lt;/DataTemplate&gt;&lt;/honu:EntityListPage.ItemTemplate&gt;
/// &lt;/honu:EntityListPage&gt;
/// </code>
/// </summary>
public class EntityListPage : ContentPage
{
    /// <summary>
    /// Bindable property for <see cref="ItemTemplate"/>.
    /// </summary>
    public static readonly BindableProperty ItemTemplateProperty = BindableProperty.Create(
        nameof(ItemTemplate), typeof(DataTemplate), typeof(EntityListPage),
        propertyChanged: (b, _, n) => ((EntityListPage)b).ListView.ItemTemplate = (DataTemplate?)n);

    /// <summary>
    /// Bindable property for <see cref="EmptyView"/>.
    /// </summary>
    public static readonly BindableProperty EmptyViewProperty = BindableProperty.Create(
        nameof(EmptyView), typeof(object), typeof(EntityListPage),
        propertyChanged: (b, _, n) => ((EntityListPage)b).ListView.EmptyView = n);

    /// <summary>
    /// Creates the page.
    /// </summary>
    public EntityListPage()
    {
        ListView = new EntityListView();
        Content = ListView;
        SetBinding(TitleProperty, new Binding(nameof(IEntityListViewModel.PageTitle)));
    }

    /// <summary>
    /// Template of one item.
    /// </summary>
    public DataTemplate? ItemTemplate
    {
        get => (DataTemplate?)GetValue(ItemTemplateProperty);
        set => SetValue(ItemTemplateProperty, value);
    }

    /// <summary>
    /// Shown when the list is empty and not loading.
    /// </summary>
    public object? EmptyView
    {
        get => GetValue(EmptyViewProperty);
        set => SetValue(EmptyViewProperty, value);
    }

    /// <summary>
    /// The list; set its search and count options here.
    /// </summary>
    public EntityListView ListView { get; }
}
