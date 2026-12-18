using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using Honu.Maui.Navigation;

namespace Honu.Maui.Popups;

/// <summary>
/// <see cref="IDialogService"/> on the toolkit popup.
/// </summary>
internal sealed class DialogService(INavigationService navigation) : IDialogService
{
    public async Task<NavigationResult<T>> ShowForResultAsync<T>(View content, IPopupOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(content);

        if (content.BindingContext is not IAcceptsNavigationResult<T> acceptor)
        {
            throw new InvalidOperationException(
                $"BindingContext of {content.GetType().Name} must implement {nameof(IAcceptsNavigationResult<T>)}<{typeof(T).Name}>.");
        }

        var page = navigation.CurrentPage ?? throw new InvalidOperationException("There is no page to show a dialog on.");
        var popup = content as Popup ?? new Popup { Content = content };
        var handle = new DialogResultHandle<T>(popup);
        acceptor.SetResultHandle(handle);

        await page.ShowPopupAsync(popup, options).ConfigureAwait(true);
        return handle.Result;
    }
}
