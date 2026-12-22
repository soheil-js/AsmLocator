# 3. Finding types

**Goal:** list and find classes and interfaces with `TypeSpec`.

<!-- run -->
```csharp
using AsmLocator;

var locator = AssemblyLocator.FromFile("Shop/bin/Release/net10.0/Shop.dll");

Console.WriteLine("-- Types in the Shop namespace --");
foreach (var type in locator.FindTypes(new TypeSpec { Namespace = "Shop" }))
    Console.WriteLine(type.FullName);

Console.WriteLine("-- One type by full name --");
var cashier = locator.GetType(TypeSpec.ByFullName("Shop.Cashier"));
Console.WriteLine($"{cashier.Name}: {cashier.Methods.Count} methods");

Console.WriteLine("-- Types that implement IDiscount --");
var discounts = locator.FindTypes(new TypeSpec
{
    Interfaces = new StringMatcher[] { "Shop.IDiscount" }
});
foreach (var type in discounts)
    Console.WriteLine(type.FullName);
```

<!-- output -->
```text
-- Types in the Shop namespace --
Shop.Product
Shop.IDiscount
Shop.StudentDiscount
Shop.Cashier
-- One type by full name --
Cashier: 12 methods
-- Types that implement IDiscount --
Shop.StudentDiscount
```

## What happened

- `new TypeSpec { ... }` sets constraints. **Every property you set must match; properties you leave out are ignored.**
- `FindTypes` returns all matches.
- `GetType` returns exactly one, and throws if there are zero or several.
- `ByFullName` needs the namespace. `ByName("Cashier")` compares only the short name.

## More constraints

```csharp
new TypeSpec { IsInterface = true }
new TypeSpec { IsSealed = true, Namespace = "Shop" }
new TypeSpec { IsNested = true }       // types declared inside other types
```

The module also contains nested types you never wrote: the compiler created them for the lambda and the `async` method. They have an empty namespace, which is why the first list does not show them. Try `new TypeSpec { IsNested = true }`. Lesson 12 explains them.

## Try it yourself

Print every **sealed, non-nested** type in `Shop`.

<details>
<summary>Solution</summary>

```csharp
var spec = new TypeSpec { Namespace = "Shop", IsSealed = true, IsNested = false };
foreach (var type in locator.FindTypes(spec))
    Console.WriteLine(type.Name);   // StudentDiscount
```

</details>

[Next: Matching text →](04-matching.md)
