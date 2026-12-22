# 5. Finding members

**Goal:** find what is inside a type.

Member searches take **two** specs: which type, then which member. A plain string works for both: for a type it means the full name, for a member it means the name.

<!-- run -->
```csharp
using AsmLocator;

var locator = AssemblyLocator.FromFile("Shop/bin/Release/net10.0/Shop.dll");
TypeSpec cashier = "Shop.Cashier";

Console.WriteLine("-- Methods (no accessors or constructors) --");
foreach (var m in locator.FindMethods(cashier, new MethodSpec { IsSpecialName = false }))
    Console.WriteLine($"{m.Name} ({m.Parameters.Count})");

Console.WriteLine("-- Fields --");
foreach (var f in locator.FindFields(cashier, new FieldSpec { IsPrivate = true, IsStatic = false }))
    Console.WriteLine(f.Name);

Console.WriteLine("-- Property and event --");
Console.WriteLine(locator.GetProperty(cashier, "IsOpen").Name);
Console.WriteLine(locator.GetEvent(cashier, "OrderCompleted").Name);

Console.WriteLine("-- Overloads --");
var byObject = locator.GetMethod(cashier, MethodSpec.Of("Add", "Shop.Product"));
var byValues = locator.GetMethod(cashier, MethodSpec.Of("Add", "System.String", "System.Int32"));
Console.WriteLine(byObject.FullName);
Console.WriteLine(byValues.FullName);

Console.WriteLine("-- Parameter --");
var price = locator.GetParameter(cashier,
    MethodSpec.Of("Add", "System.String", "System.Int32"), ParameterSpec.At(1));
Console.WriteLine($"{price.Name}: {price.ParameterType.FullName}");
```

<!-- output -->
```text
-- Methods (no accessors or constructors) --
Welcome (1)
Add (1)
Add (2)
Total (0)
WithTax (1)
Checkout (0)
CountExpensive (0)
PrintReceiptAsync (0)
-- Fields --
_cart
OrderCompleted
-- Property and event --
IsOpen
OrderCompleted
-- Overloads --
System.Void Shop.Cashier::Add(Shop.Product)
System.Void Shop.Cashier::Add(System.String, System.Int32)
-- Parameter --
price: System.Int32
```

## Important details

- `OrderCompleted` appears among the fields too: the compiler stores the event handlers in a hidden field with the same name.
- Type names are CLR names: `System.Int32`, not `int`.
- `this` is never counted as a parameter.
- Constructors are called `.ctor`: use `MethodSpec.Constructor("System.String", "System.Int32")`.
- `MethodSpec.NoParameters("Total")` matches only the overload without parameters.

## Refining with `with`

Specs are immutable records. `with` makes a modified copy:

```csharp
var anyAdd = MethodSpec.ByName("Add");
var twoArgs = anyAdd with { ParameterCount = 2 };
```

## Try it yourself

Find every method of `Cashier` that returns `System.Int32`.

<details>
<summary>Solution</summary>

```csharp
foreach (var m in locator.FindMethods(cashier, new MethodSpec { ReturnType = "System.Int32" }))
    Console.WriteLine(m.Name);   // Total, WithTax, CountExpensive
```

</details>

[Next: Find, Get and errors →](06-find-get-errors.md)
