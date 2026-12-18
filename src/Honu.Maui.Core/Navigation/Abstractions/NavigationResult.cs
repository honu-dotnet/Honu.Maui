namespace Honu.Maui.Navigation;

/// <summary>
/// Outcome of a navigate-for-result; distinguishes "cancelled" from a confirmed <c>default(T)</c>.
/// </summary>
public readonly struct NavigationResult<T>
{
    private NavigationResult(bool isConfirmed, T? value)
    {
        IsConfirmed = isConfirmed;
        Value = value;
    }

    /// <summary>
    /// A cancelled result (the page left the stack without confirming).
    /// </summary>
    public static NavigationResult<T> Cancelled => default;

    /// <summary>
    /// Whether the result was confirmed.
    /// </summary>
    public bool IsConfirmed { get; }

    /// <summary>
    /// The confirmed value; <c>default</c> when cancelled.
    /// </summary>
    public T? Value { get; }

    /// <summary>
    /// Creates a confirmed result carrying <paramref name="value"/>.
    /// </summary>
    public static NavigationResult<T> Confirmed(T value) => new(true, value);
}
