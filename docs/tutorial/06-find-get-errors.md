# 6. Find, Get and errors

**Goal:** know exactly what each lookup does when things go wrong.

| Name | Returns | Zero matches | Several matches |
|---|---|---|---|
| `FindX` | first match | `null` | the first |
| `FindXs` | all matches | empty | all |
| `GetX` | the only match | throws | throws |
| `EditX` | runs your callback | throws | throws |

<!-- run -->
```csharp
using AsmLocator;

var locator = AssemblyLocator.FromFile("Shop/bin/Release/net10.0/Shop.dll");
TypeSpec cashier = "Shop.Cashier";

var missing = locator.FindMethod(cashier, "Refund");
Console.WriteLine(missing is null ? "Refund: not there" : "Refund: found");

try
{
    locator.GetMethod(cashier, "Refund");
}
catch (MemberNotFoundException ex)
{
    Console.WriteLine(ex.Message);
}

try
{
    locator.GetMethod(cashier, "Add");   // two overloads
}
catch (MemberNotFoundException ex)
{
    Console.WriteLine(ex.Message);
}
```

<!-- output -->
```text
Refund: not there
Method(Name=Refund) in Type(FullName=Shop.Cashier) was not found.
Method(Name=Add) in Type(FullName=Shop.Cashier) is ambiguous (more than one match). Make the spec more specific.
```

## Which should I use?

In a tool that **must** change something, use `Get` or `Edit`: a loud failure is better than a patch that silently does nothing. Use `Find` when the target is optional.

## Fixing a "not found"

1. Print what really exists: `foreach (var m in locator.FindMethods(cashier, new MethodSpec())) Console.WriteLine(m.FullName);`
2. Check the namespace, upper and lower case, and CLR type names.
3. Print your spec: `Console.WriteLine(spec)`.

## One subtlety

`FindXs` searches **all** types that match the type spec. `GetX` first requires the type spec to match **exactly one** type. See [Find, Get and Edit](../articles/lookup-semantics.md).

## Try it yourself

Make the ambiguous `GetMethod(cashier, "Add")` succeed in two different ways.

<details>
<summary>Solution</summary>

```csharp
locator.GetMethod(cashier, MethodSpec.Of("Add", "Shop.Product"));
locator.GetMethod(cashier, MethodSpec.ByName("Add") with { ParameterCount = 2 });
```

</details>

[Next: Reading CIL →](07-reading-il.md)
