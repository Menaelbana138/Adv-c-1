namespace Adv_c_1.Generics;

/// <summary>Q18: Each closed generic type has its own static field.</summary>
public class GenericCounter<T>
{
    public static int Count;

    public GenericCounter()
    {
        Count++;
    }
}
