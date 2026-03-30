namespace Adv_c_1.Generics;

/// <summary>Q2: Generic container with Add and Get.</summary>
public class Container<T>
{
    private readonly List<T> _items = new();

    public void Add(T item) => _items.Add(item);

    public T? Get(int index) =>
        index >= 0 && index < _items.Count ? _items[index] : default;
}
