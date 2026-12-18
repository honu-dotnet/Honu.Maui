using System.Diagnostics.CodeAnalysis;

namespace Honu.Maui.Navigation;

/// <summary>
/// Configuration of Honu.Maui.Navigation, passed to <c>UseHonuNavigation</c>.
/// </summary>
public class HonuNavigationOptions
{
    private readonly List<Type> _interceptorTypes = [];
    private readonly List<Action<IServiceCollection>> _interceptorRegistrations = [];

    /// <summary>
    /// The <see cref="INavigationHost"/> implementation to use.
    /// </summary>
    [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
    public Type HostType { get; private set; } = typeof(NavigationPageHost);

    /// <summary>
    /// Interceptors registered through <see cref="AddInterceptor{TInterceptor}"/>.
    /// </summary>
    public IReadOnlyList<Type> InterceptorTypes => _interceptorTypes;

    /// <summary>
    /// Under <see cref="NavigationPageHost"/>, replace the nav-bar back button of guarded pages with Honu's own
    /// so the guard is consulted. Default true on iOS only: on Android and Windows the standard button goes through
    /// <see cref="HonuNavigationPage"/>, which consults the guard itself.
    /// </summary>
    public bool ReplaceBackButtonOnGuardedPages { get; set; } = OperatingSystem.IsIOS();

    /// <summary>
    /// Caption of Honu's replacement back button.
    /// </summary>
    public string BackButtonText { get; set; } = "‹";

    /// <summary>
    /// Use <see cref="NavigationPageHost"/> (default).
    /// </summary>
    public HonuNavigationOptions UseNavigationPage()
    {
        HostType = typeof(NavigationPageHost);
        return this;
    }

    /// <summary>
    /// Use <see cref="ShellHost"/>.
    /// </summary>
    public HonuNavigationOptions UseShell()
    {
        HostType = typeof(ShellHost);
        return this;
    }

    /// <summary>
    /// Registers an interceptor type as a singleton <see cref="IPageNavigationInterceptor"/>.
    /// </summary>
    public HonuNavigationOptions AddInterceptor<[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TInterceptor>()
        where TInterceptor : class, IPageNavigationInterceptor
    {
        _interceptorTypes.Add(typeof(TInterceptor));
        _interceptorRegistrations.Add(static services => services.AddSingleton<IPageNavigationInterceptor, TInterceptor>());
        return this;
    }

    /// <summary>
    /// Registers the interceptors. Each registration keeps its type argument, so trimming keeps the constructors.
    /// </summary>
    internal void RegisterInterceptors(IServiceCollection services)
    {
        foreach (var register in _interceptorRegistrations)
        {
            register(services);
        }
    }
}
