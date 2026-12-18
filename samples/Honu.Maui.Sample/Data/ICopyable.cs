namespace Honu.Maui.Sample;

/// <summary>
/// Lets the in-memory store hand out copies, so edits stay local until saved, and assign keys.
/// </summary>
public interface ICopyable<out T>
{
    T Copy();

    /// <summary>
    /// Assigns the key of a newly saved entity.
    /// </summary>
    void SetId(int id);
}
