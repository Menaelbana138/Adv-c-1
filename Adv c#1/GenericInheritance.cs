namespace Adv_c_1.Generics;

/// <summary>Q19: Inheriting from a generic class.</summary>
public class RepositoryBase<T> where T : class
{
    protected readonly List<T> _items = new();

    protected void Store(T item) => _items.Add(item);

    public int Count => _items.Count;
}

public class StringRepository : RepositoryBase<string>
{
    public void AddString(string s) => Store(s);
}
