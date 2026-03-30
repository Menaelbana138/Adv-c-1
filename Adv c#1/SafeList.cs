namespace Adv_c_1.Generics;

/// <summary>Q14: SafeList uses default (Q13) when index is out of range instead of throwing.</summary>
public class SafeList<T>
{
    private readonly List<T> _items = new();

    public void Add(T item) => _items.Add(item);

    /// <summary>Invalid index returns default (null for reference types, 0 for numeric structs).</summary>
    public T? this[int index] =>
        index >= 0 && index < _items.Count ? _items[index] : default;
}
