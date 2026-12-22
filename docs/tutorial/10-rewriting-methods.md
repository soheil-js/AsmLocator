# 10. Rewriting methods

**Goal:** replace a whole body, edit a property getter and change metadata.

<!-- run -->
```csharp
using System.Reflection;
using AsmLocator;
using AsmResolver.DotNet.Code.Cil;
using AsmResolver.PE.DotNet.Cil;

var locator = AssemblyLocator.FromFile("Shop/bin/Release/net10.0/Shop.dll");
TypeSpec cashier = "Shop.Cashier";

static void Reset(CilMethodBody body)
{
    body.Instructions.Clear();
    body.LocalVariables.Clear();
    body.ExceptionHandlers.Clear();
}

// The getter of IsOpen: return true;
locator.EditBody(cashier, PropertySpec.ByName("IsOpen"), PropertyAccessor.Get, body =>
{
    Reset(body);
    body.Instructions.Add(CilOpCodes.Ldc_I4_1);
    body.Instructions.Add(CilOpCodes.Ret);
});

// WithTax: return amount;
locator.EditBody(cashier, "WithTax", body =>
{
    Reset(body);
    body.Instructions.Add(CilOpCodes.Ldarg_1);
    body.Instructions.Add(CilOpCodes.Ret);
});

// Metadata: allow other classes to inherit from StudentDiscount.
locator.EditType("Shop.StudentDiscount", type => type.IsSealed = false);

Directory.CreateDirectory("patched");
locator.Save("patched/Shop.dll");

var assembly = Assembly.LoadFile(Path.GetFullPath("patched/Shop.dll"));
var type = assembly.GetType("Shop.Cashier")!;
var instance = Activator.CreateInstance(type);

Console.WriteLine($"IsOpen: {type.GetProperty("IsOpen")!.GetValue(instance)}");
Console.WriteLine($"WithTax(200): {type.GetMethod("WithTax")!.Invoke(instance, [200])}");
Console.WriteLine($"Sealed: {assembly.GetType("Shop.StudentDiscount")!.IsSealed}");
```

<!-- output -->
```text
IsOpen: True
WithTax(200): 200
Sealed: False
```

## Why clear all three lists?

Exception handlers point at instructions. If you remove the instructions but keep the handlers, the module cannot be written correctly. Old locals are only dead weight.

## Event accessors

The same overloads exist for events:

```csharp
var add = locator.GetBody(cashier, EventSpec.ByName("OrderCompleted"), EventAccessor.Add);
```

## Try it yourself

Make `Total` always return 0.

<details>
<summary>Solution</summary>

```csharp
locator.EditBody(cashier, "Total", body =>
{
    Reset(body);
    body.Instructions.Add(CilOpCodes.Ldc_I4_0);
    body.Instructions.Add(CilOpCodes.Ret);
});
```

</details>

[Next: Inserting and redirecting code →](11-advanced-il.md)
