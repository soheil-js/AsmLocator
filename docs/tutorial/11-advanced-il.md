# 11. Inserting and redirecting code

**Goal:** add new instructions to existing code safely.

## Three ideas

1. **Importing.** A module can only call methods it has a reference to. `locator.Module.DefaultImporter` creates that reference.
2. **Stack balance.** `ldstr` pushes one value and `Console.WriteLine(string)` pops one, so the pair changes nothing and can be inserted between statements.
3. **Labels.** A branch can point at an instruction object. Insert new instructions and branch to them by reference, never by a hard-coded offset.

<!-- run -->
```csharp
using System.Reflection;
using AsmLocator;
using AsmResolver.DotNet.Code.Cil;
using AsmResolver.PE.DotNet.Cil;

var locator = AssemblyLocator.FromFile("Shop/bin/Release/net10.0/Shop.dll");
TypeSpec cashier = "Shop.Cashier";

var writeLine = locator.Module.DefaultImporter.ImportMethod(
    typeof(Console).GetMethod(nameof(Console.WriteLine), [typeof(string)])!);

// 1. Log at the start of Total().
locator.EditBody(cashier, "Total", body =>
{
    body.Instructions.Insert(0, new CilInstruction(CilOpCodes.Ldstr, "[log] Total called"));
    body.Instructions.Insert(1, new CilInstruction(CilOpCodes.Call, writeLine));
});

// 2. Add a guard to WithTax: if (amount <= 0) return 0;
locator.EditBody(cashier, "WithTax", body =>
{
    var original = body.Instructions[0];
    CilInstruction[] guard =
    [
        new(CilOpCodes.Ldarg_1),
        new(CilOpCodes.Ldc_I4_0),
        new(CilOpCodes.Bgt, original.CreateLabel()),   // amount > 0: run the original code
        new(CilOpCodes.Ldc_I4_0),
        new(CilOpCodes.Ret)
    ];
    body.Instructions.InsertRange(0, guard);
});

Directory.CreateDirectory("patched");
locator.Save("patched/Shop.dll");

var type = Assembly.LoadFile(Path.GetFullPath("patched/Shop.dll")).GetType("Shop.Cashier")!;
var instance = Activator.CreateInstance(type);

Console.WriteLine(type.GetMethod("Checkout")!.Invoke(instance, null));
Console.WriteLine(type.GetMethod("WithTax")!.Invoke(instance, [-5]));
```

<!-- output -->
```text
Checking out
[log] Total called
Total: 0
0
```

## Redirecting a call

Replace only the operand, and choose a method with the **same parameters and return type**:

```csharp
locator.EditInstructions(cashier, "Checkout",
    InstructionSpec.Call("*Console::WriteLine(System.String)"),
    (body, match) => match.Instruction.Operand = myReplacement);
```

## Removing a call

`ReplaceWithNop()` on a call leaves its arguments on the stack. For `Console.WriteLine("text")`, nop **both** the `ldstr` and the `call`:

```csharp
locator.EditBody(cashier, "Checkout", body =>
{
    var hits = body.FindPattern([
        InstructionSpec.LdStr("*"),
        InstructionSpec.Call("*Console::WriteLine(System.String)")
    ]).ToList();

    foreach (var instruction in hits.SelectMany(h => h.Instructions))
        instruction.ReplaceWithNop();
});
```

## Be careful with

- **Branches into your insertion point.** A jump that targeted the old first instruction still does, and skips code you inserted before it.
- **`try` blocks.** Check whether your new instructions fall inside or outside the handler range.
- **Verification.** For complex edits, run a tool such as ILVerify on the saved file.

## Try it yourself

Print `[log] Welcome called` at the start of `Welcome`.

<details>
<summary>Solution</summary>

```csharp
locator.EditBody(cashier, "Welcome", body =>
{
    body.Instructions.Insert(0, new CilInstruction(CilOpCodes.Ldstr, "[log] Welcome called"));
    body.Instructions.Insert(1, new CilInstruction(CilOpCodes.Call, writeLine));
});
```

</details>

[Next: Searching the whole module →](12-whole-module.md)
