using Adv_c_1.Generics;

// Q1: What is a generic class / why generics?
// A type or member parameterized by type placeholders (e.g. T). One implementation, many concrete types;
// compile-time safety, no boxing for value types, clearer APIs than object.

// Q2: Generic class Container<T> with Add and Get.
Console.WriteLine("=== Q2 Container<T> ===");
var container = new Container<int>();
container.Add(10);
container.Add(20);
Console.WriteLine($"Get(1): {container.Get(1)}, Get(99) invalid index: {container.Get(99)} (default for int)");

// Q3: Multiple type parameters: Pair<TKey, TValue> holds two unrelated type arguments.
Console.WriteLine("\n=== Q3 Pair<TKey,TValue> ===");
var pair = new Pair<string, int> { Key = "Age", Value = 30 };
Console.WriteLine($"{pair.Key}: {pair.Value}");

// Q4: Generic method Swap<T> - type params on the method, not only on the containing type.
Console.WriteLine("\n=== Q4 Swap<T> ===");
var x = 1;
var y = 2;
GenericMethods.Swap(ref x, ref y);
Console.WriteLine($"After swap: x={x}, y={y}");

// Q5: FindMax<T> needs IComparable<T> so CompareTo exists for any T you pass.
Console.WriteLine("\n=== Q5 FindMax<T> ===");
Console.WriteLine($"Max: {GenericMethods.FindMax(new[] { 3, 7, 2 })}");

// Q6: Generic interface IRepository<T> - contract shared by many entity types.
Console.WriteLine("\n=== Q6 IRepository<T> ===");
var repo = new InMemoryProductRepository();
repo.Add(new Product { Name = "Book" });
Console.WriteLine($"Products: {string.Join(", ", repo.GetAll().Select(p => p.Name))}");

// Q7-Q12: Constraints limit which Ts are valid: struct, class, new(), interface, base class, or combined.
Console.WriteLine("\n=== Q7 struct / Q8 class / Q9 new() / Q10 interface / Q11 base / Q12 multiple ===");
Console.WriteLine($"IsDefault(0): {StructConstraintExample.IsDefault(0)}");
string? s = "hi";
ClassConstraintExample.ClearRef(ref s);
Console.WriteLine($"After ClearRef (class constraint): s is null = {s is null}");
var created = NewConstraintExample.Create<TrackableDto>();
Console.WriteLine($"new() constraint instance: {created.GetType().Name}");
var identified = new IdentifiedThing { Id = 5 };
Console.WriteLine($"interface constraint Id: {InterfaceConstraintExample.GetId(identified)}");
var entity = new ConcreteEntity { Id = 42 };
Console.WriteLine($"base class constraint Id: {BaseClassConstraintExample.GetEntityId(entity)}");
var merged = MultiConstraintExample.CloneDefault<TrackableDto>();
Console.WriteLine($"multiple constraints - new DTO ModifiedUtc: {merged.ModifiedUtc.Kind}");

// Q13: default(T) in generics - zero/null for T; use when T is unknown (no literal for "empty").
Console.WriteLine("\n=== Q13 default keyword ===");
T? SampleDefault<T>() => default;
Console.WriteLine($"default(int): {SampleDefault<int>()}, default(string): {SampleDefault<string>() ?? "null"}");

// Q14: SafeList<T> indexer returns default when index is out of range (no exception).
Console.WriteLine("\n=== Q14 SafeList<T> ===");
var safe = new SafeList<string>();
safe.Add("a");
Console.WriteLine($"safe[0]={safe[0]}, safe[5]={safe[5] ?? "null (invalid index)"}");

// Q15: Covariance - out T; outputs vary with subtype. Q16: Contravariance - in T; inputs vary with supertype (see Q17 below).
Console.WriteLine("\n=== Q15-Q17 Covariance / Contravariance ===");
var fruit = VarianceDemo.GetCovariantReader().Read();
Console.WriteLine($"Covariant reader returned: {fruit.Name}");
var cmp = VarianceDemo.GetContravariantComparer();
Console.WriteLine($"Contravariant Compare apples: {cmp.Compare(new Apple { Name = "a" }, new Apple { Name = "b" })}");
Console.WriteLine("Covariance: producers (out) - you can use a narrower T implementation where a wider T is expected.");
Console.WriteLine("Contravariance: consumers (in) - you can use a wider T comparer where a narrower T is expected.");
// Q17: Covariance lets you return more specific T out; contravariance lets you accept more general T in - opposite directions of subtyping.

// Q18: Static members exist per closed generic (List<int> vs List<string> each has own static storage).
Console.WriteLine("\n=== Q18 static in generic types ===");
_ = new GenericCounter<int>();
_ = new GenericCounter<int>();
_ = new GenericCounter<string>();
Console.WriteLine($"GenericCounter<int>.Count: {GenericCounter<int>.Count}, GenericCounter<string>.Count: {GenericCounter<string>.Count}");

// Q19: Derive from generic base RepositoryBase<T> and fix T (e.g. string) in the subclass.
Console.WriteLine("\n=== Q19 inherit generic class ===");
var strings = new StringRepository();
strings.AddString("one");
strings.AddString("two");
Console.WriteLine($"StringRepository.Count: {strings.Count}");

// Q20: Cache<TKey,TValue> - Add/Get/Remove/Contains; optional TTL drops expired entries on Get/Contains.
Console.WriteLine("\n=== Q20 Cache<TKey,TValue> with expiration ===");
var cache = new Cache<string, string>();
cache.Add("a", "one");
cache.Add("b", "two", TimeSpan.FromMilliseconds(50));
Console.WriteLine($"Contains 'b' before sleep: {cache.Contains("b")}");
await Task.Delay(75);
Console.WriteLine($"Get 'b' after expiry: '{cache.Get("b") ?? "null"}', Contains: {cache.Contains("b")}");
cache.Add("c", "three");
Console.WriteLine($"Remove 'c': {cache.Remove("c")}, Contains 'c': {cache.Contains("c")}");

Console.WriteLine("\nDone.");
