namespace Adv_c_1.Generics;

/// <summary>Q4-Q5: Static helpers showing generic methods (type args inferred or explicit).</summary>
public static class GenericMethods
{
    /// <summary>Q4: Generic method - swap two references.</summary>
    public static void Swap<T>(ref T a, ref T b)
    {
        (a, b) = (b, a);
    }

    /// <summary>Q5: Find maximum in a sequence.</summary>
    public static T? FindMax<T>(IEnumerable<T> items) where T : IComparable<T>
    {
        using var e = items.GetEnumerator();
        if (!e.MoveNext())
            return default;

        T max = e.Current;
        while (e.MoveNext())
        {
            if (e.Current.CompareTo(max) > 0)
                max = e.Current;
        }

        return max;
    }
}
