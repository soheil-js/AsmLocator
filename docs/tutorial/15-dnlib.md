# 15. dnlib with DnLocator

**Goal:** use everything you learned with [dnlib](https://github.com/0xd4d/dnlib).

**DnLocator** is built from the same source as AsmLocator. Specs and the `Find` / `Get` / `Edit` rules are the same; only the returned objects are dnlib types.

```bash
dotnet new console -n DnLab
dotnet add DnLab package DnLocator
```

Replace `DnLab/Program.cs`:

<!-- run:dn -->
```csharp
using DnLocator;
using dnlib.DotNet.Emit;

var locator = AssemblyLocator.FromFile("Shop/bin/Release/net10.0/Shop.dll");
TypeSpec cashier = "Shop.Cashier";

// Searching looks identical.
foreach (var match in locator.FindInstructions(cashier, "Checkout", InstructionSpec.Call("*WriteLine*")))
    Console.WriteLine(InstructionSpec.DescribeOperand(match.Instruction));

// Editing uses dnlib's instruction types.
locator.EditBody(cashier, PropertySpec.ByName("IsOpen"), PropertyAccessor.Get, body =>
{
    body.Instructions.Clear();
    body.Variables.Clear();               // AsmResolver calls this LocalVariables
    body.ExceptionHandlers.Clear();
    body.Instructions.Add(OpCodes.Ldc_I4_1.ToInstruction());
    body.Instructions.Add(OpCodes.Ret.ToInstruction());
});

Directory.CreateDirectory("patched");
locator.Save("patched/Shop.dll");
Console.WriteLine("saved");
```

```bash
dotnet run --project DnLab
```

<!-- output -->
```text
System.Void System.Console::WriteLine(System.String)
saved
```

## Translation table

| AsmResolver | dnlib |
|---|---|
| `MethodDefinition` | `MethodDef` |
| `body.LocalVariables` | `body.Variables` |
| `CilOpCodes.Ret` | `OpCodes.Ret` |
| `i.IsLdcI4()`, `i.GetLdcI4Constant()` | `i.IsLdcI4()`, `i.GetLdcI4Value()` |
| `Module.DefaultImporter.ImportMethod(m)` | `new Importer(Module).Import(m)` |

See [Using dnlib](../articles/dnlib.md) for what DnLocator normalizes.

[Next: Final project →](16-final-project.md)
