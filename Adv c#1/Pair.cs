namespace Adv_c_1.Generics;

/// <summary>Q3: Multiple type parameters - key/value pair.</summary>
public class Pair<TKey, TValue>
{
    public TKey Key { get; set; } = default!;
    public TValue Value { get; set; } = default!;
}
