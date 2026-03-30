namespace Adv_c_1.Generics;

/// <summary>Q6: Generic interface - typical repository contract.</summary>
public interface IRepository<T> where T : class
{
    T? GetById(int id);
    void Add(T entity);
    void Update(T entity);
    void Delete(int id);
    IEnumerable<T> GetAll();
}

/// <summary>Sample in-memory implementation of IRepository for demo.</summary>
public class InMemoryProductRepository : IRepository<Product>
{
    private readonly Dictionary<int, Product> _store = new();
    private int _nextId = 1;

    public void Add(Product entity)
    {
        entity.Id = _nextId++;
        _store[entity.Id] = entity;
    }

    public void Delete(int id) => _store.Remove(id);

    public IEnumerable<Product> GetAll() => _store.Values;

    public Product? GetById(int id) => _store.GetValueOrDefault(id);

    public void Update(Product entity)
    {
        if (_store.ContainsKey(entity.Id))
            _store[entity.Id] = entity;
    }
}

/// <summary>Demo entity type satisfying IRepository&lt;T&gt; where T : class.</summary>
public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
}
