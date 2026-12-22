# 12. Searching the whole module

**Goal:** find things when you do not know where they are.

## Compiler-generated code

The compiler moves lambdas and `async` logic into other methods, often in hidden nested types. The string `"Receipt printed"` is **not** in `PrintReceiptAsync`.

<!-- run -->
```csharp
using AsmLocator;

var locator = AssemblyLocator.FromFile("Shop/bin/Release/net10.0/Shop.dll");

var allMethods = locator.FindTypes(new TypeSpec())
    .SelectMany(t => t.FindMethods(new MethodSpec { HasBody = true }))
    .ToList();

Console.WriteLine("-- Who holds the receipt text? --");
var holders = allMethods.Where(m =>
    m.CilMethodBody!.FindInstructions(InstructionSpec.LdStr("Receipt printed")).Any());
foreach (var m in holders)
    Console.WriteLine($"{m.DeclaringType!.FullName} :: {m.Name}");

Console.WriteLine("-- Who calls WithTax? --");
var callers = allMethods.Where(m =>
    m.CilMethodBody!.FindInstructions(InstructionSpec.Call("*Cashier::WithTax*")).Any());
foreach (var m in callers)
    Console.WriteLine(m.Name);

Console.WriteLine("-- Find by behaviour, not by name --");
var shape = MethodSpec.Of("*", "System.Int32") with
{
    ReturnType = "System.Int32",
    BodyContains = [InstructionSpec.WithMnemonic("div")]
};
foreach (var m in allMethods.Where(shape.Matches))
    Console.WriteLine($"{m.DeclaringType!.Name}.{m.Name}");
```

<!-- output -->
```text
-- Who holds the receipt text? --
Shop.Cashier+<PrintReceiptAsync>d__14 :: MoveNext
-- Who calls WithTax? --
Checkout
-- Find by behaviour, not by name --
StudentDiscount.Apply
Cashier.WithTax
```

## Where compiled code goes

| C# feature | Look in |
|---|---|
| `async`, `yield` | `MoveNext` of a nested type named like `<Method>d__N` |
| lambdas | methods named like `<Method>b__N_N` |
| auto-properties | a field named `<Name>k__BackingField` |

The numbers can change between builds, so use wildcards: `TypeSpec.ByName("<PrintReceiptAsync>*")`.

## Obfuscated or changing code

When names are meaningless, describe **shape and behaviour**: parameter types, return type, flags, `BodyContains` and instruction patterns. Avoid fixed offsets and indexes.

## Performance

`BodyContains` and instruction searches decode method bodies. Combine them with cheap constraints, and call `ToList()` once if you reuse results.

## Try it yourself

Find every method in the module that creates a `Product`.

<details>
<summary>Solution</summary>

```csharp
var creators = allMethods.Where(new MethodSpec
{
    BodyContains = [InstructionSpec.NewObj("*Shop.Product::.ctor*")]
}.Matches);   // Add(string, int)
```

</details>

[Next: Building a real patcher →](13-real-patcher.md)
