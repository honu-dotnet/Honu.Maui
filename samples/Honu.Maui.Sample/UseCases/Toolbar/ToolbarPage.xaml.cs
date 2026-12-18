using Honu.Maui.Toolbar;

namespace Honu.Maui.Sample;

/// <summary>
/// Declares its toolbar once in the constructor. The items are rebuilt whenever the view model changes.
/// An item can also be removed and registered again while the page is shown.
/// </summary>
public partial class ToolbarPage : ContentPage
{
    private const string Star = "Toolbar.Star";

    private readonly ToolbarViewModel _viewModel;

    public ToolbarPage(ToolbarViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        AddStar();

        this.CreateToolbarItem("Toolbar.Reset")
            .UseText("Reset")
            .UseVisibilityEvaluator<ToolbarViewModel>(vm => vm.Count > 0)
            .UseCommand(new Command(() => viewModel.Count = 0))
            .UsePriority(0)
            .Register();

        this.CreateToolbarItem("Toolbar.Count")
            .UseBinding(MenuItem.TextProperty, () => Binding.Create(static (ToolbarViewModel vm) => vm.CountText))
            .UseCommand(viewModel.AddCommand)
            .UseOrder(ToolbarItemOrder.Secondary)
            .Register();

        this.CreateToolbarItem("Toolbar.Help")
            .UseText("Help")
            .UseVisibilityEvaluator<ToolbarViewModel>(vm => vm.IsHelpOffered)
            .UseCommand<ToolbarViewModel>(_ => DisplayAlertAsync("Help", "Items follow the view model.", "OK"))
            .UseOrder(ToolbarItemOrder.Secondary)
            .Register();
    }

    private void AddStar()
        => this.CreateToolbarItem(Star)
            .UseText("Favourite")
            .UseIconEvaluator<ToolbarViewModel>(vm => vm.IsFavourite ? "star_active.png" : "star.png")
            .UseCommand(new Command(() => _viewModel.IsFavourite = !_viewModel.IsFavourite))
            .UsePriority(1)
            .Register();

    private void OnToggleStar(object? sender, EventArgs e)
    {
        var removed = this.RemoveToolbarItem(Star);

        if (!removed)
        {
            AddStar();
        }

        StarButton.Text = removed ? "Add the star" : "Remove the star";
    }
}
