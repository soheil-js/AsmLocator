# 9. Your first patch

**Goal:** edit, save and verify. We change the welcome text and raise the tax from 7% to 9%.

<!-- run -->
```csharp
using System.Reflection;
using AsmLocator;
using AsmResolver.PE.DotNet.Cil;

var locator = AssemblyLocator.FromFile("Shop/bin/Release/net10.0/Shop.dll");
TypeSpec cashier = "Shop.Cashier";

// 1. Change a string literal.
locator.EditInstructions(cashier, "Welcome", InstructionSpec.LdStr("Welcome, "),
    (body, match) => match.Instruction.Operand = "Good morning, ");

// 2. Change a constant. ldc.i4.7 has no operand, so replace opcode and operand.
locator.EditInstructions(cashier, "WithTax", InstructionSpec.Op(CilOpCodes.Ldc_I4_7),
    (body, match) =>
    {
        match.Instruction.OpCode = CilOpCodes.Ldc_I4_S;
        match.Instruction.Operand = (sbyte)9;
    });

// 3. Save to a NEW file.
Directory.CreateDirectory("patched");
locator.Save("patched/Shop.dll");

// 4. Verify by running the patched code.
var assembly = Assembly.LoadFile(Path.GetFullPath("patched/Shop.dll"));
var type = assembly.GetType("Shop.Cashier")!;
var instance = Activator.CreateInstance(type);

Console.WriteLine(type.GetMethod("Welcome")!.Invoke(instance, ["Ada"]));
Console.WriteLine(type.GetMethod("WithTax")!.Invoke(instance, [200]));
```

<!-- output -->
```text
Good morning, Ada
218
```

## What to remember

- `EditInstructions` runs your callback for each match, from last to first, and **throws if nothing matches**.
- AsmLocator recalculates instruction offsets after the edit. It does **not** check that your IL is valid.
- The operand type must fit the opcode: `ldc.i4.s` takes an `sbyte` (-128 to 127), `ldc.i4` takes an `int`.
- Never save over your input.

## Try it yourself

Change the text `"Checking out"` to `"Please wait"`.

<details>
<summary>Solution</summary>

```csharp
locator.EditInstructions(cashier, "Checkout", InstructionSpec.LdStr("Checking out"),
    (body, match) => match.Instruction.Operand = "Please wait");
```

</details>

[Next: Rewriting methods →](10-rewriting-methods.md)
