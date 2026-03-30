namespace Adv_c_1.Generics;

/// <summary>Q7: struct constraint - only value types (unmanaged not required here).</summary>
public static class StructConstraintExample
{
    public static bool IsDefault<T>(T value) where T : struct =>
        EqualityComparer<T>.Default.Equals(value, default);
}

/// <summary>Q8: 'class' constraint — reference types only.</summary>
public static class ClassConstraintExample
{
    public static void ClearRef<T>(ref T? value) where T : class
    {
        value = null;
    }
}

/// <summary>Q9: new() constraint - type must have parameterless constructor.</summary>
public static class NewConstraintExample
{
    public static T Create<T>() where T : new()
    {
        return new T();
    }
}

/// <summary>Q10: Marker interface used in where T : IIdentified.</summary>
public interface IIdentified
{
    int Id { get; }
}

/// <summary>Q10: Interface constraint.</summary>
public static class InterfaceConstraintExample
{
    public static int GetId<T>(T item) where T : IIdentified
    {
        return item.Id;
    }
}

/// <summary>Q11: Base type used in where T : EntityBase.</summary>
public abstract class EntityBase
{
    public int Id { get; set; }
}

/// <summary>Q11: Base class constraint.</summary>
public static class BaseClassConstraintExample
{
    public static int GetEntityId<T>(T entity) where T : EntityBase
    {
        return entity.Id;
    }
}

/// <summary>Q12: Multiple constraints: class + interface + new().</summary>
/// <summary>Q12: Part of a multiple-constraint example (with ITrackable, new()).</summary>
public abstract class EntityDto
{
    public int Id { get; set; }
}

public interface ITrackable
{
    DateTime ModifiedUtc { get; set; }
}

public static class MultiConstraintExample
{
    public static T CloneDefault<T>() where T : EntityDto, ITrackable, new()
    {
        return new T { ModifiedUtc = DateTime.UtcNow };
    }
}

/// <summary>Concrete type meeting EntityDto + ITrackable + parameterless ctor.</summary>
public class TrackableDto : EntityDto, ITrackable
{
    public DateTime ModifiedUtc { get; set; }
}

/// <summary>Demo type for interface constraint (Q10).</summary>
public class IdentifiedThing : IIdentified
{
    public int Id { get; set; }
}

/// <summary>Concrete EntityBase for Q11 (cannot instantiate abstract base).</summary>
public class ConcreteEntity : EntityBase { }
