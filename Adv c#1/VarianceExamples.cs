namespace Adv_c_1.Generics;

// Q15: Covariance — 'out' lets IFruitReader<Apple> substitute for IFruitReader<Fruit>
public interface IFruitReader<out T> where T : Fruit
{
    T Read();
}

// Q16: Contravariance — 'in' lets IFruitComparer<Fruit> substitute where IFruitComparer<Apple> is needed
public interface IFruitComparer<in T> where T : Fruit
{
    int Compare(T a, T b);
}

public class Fruit { public string Name { get; set; } = ""; }
public class Apple : Fruit { }

public class AppleReader : IFruitReader<Apple>
{
    public Apple Read() => new() { Name = "Apple" };
}

public class FruitComparerImpl : IFruitComparer<Fruit>
{
    public int Compare(Fruit a, Fruit b) =>
        string.CompareOrdinal(a.Name, b.Name);
}

/// <summary>Q15-Q17: Assignments that compile only when interface type params are covariant (out) or contravariant (in).</summary>
public static class VarianceDemo
{
    public static IFruitReader<Fruit> GetCovariantReader()
    {
        IFruitReader<Apple> appleReader = new AppleReader();
        IFruitReader<Fruit> fruitReader = appleReader; // covariance (out)
        return fruitReader;
    }

    public static IFruitComparer<Apple> GetContravariantComparer()
    {
        IFruitComparer<Fruit> fruitComparer = new FruitComparerImpl();
        IFruitComparer<Apple> appleComparer = fruitComparer; // contravariance (in)
        return appleComparer;
    }
}
