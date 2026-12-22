# 8. Searching instructions

**Goal:** find calls, strings, constants and sequences.

<!-- run -->
```csharp
using AsmLocator;
using AsmResolver.PE.DotNet.Cil;

var locator = AssemblyLocator.FromFile("Shop/bin/Release/net10.0/Shop.dll");
TypeSpec cashier = "Shop.Cashier";

Console.WriteLine("-- Calls inside Checkout --");
foreach (var match in locator.FindInstructions(cashier, "Checkout", InstructionSpec.Call("*")))
    Console.WriteLine($"[{match.Index}] {InstructionSpec.DescribeOperand(match.Instruction)}");

Console.WriteLine("-- Strings --");
foreach (var match in locator.FindInstructions(cashier, "Checkout", InstructionSpec.LdStr("*")))
    Console.WriteLine($"[{match.Index}] {match.Instruction.Operand}");

Console.WriteLine("-- The constant 7 --");
var seven = new InstructionSpec
{
    Where = i => i.IsLdcI4() && i.GetLdcI4Constant() == 7
};
var found = locator.GetInstruction(cashier, "WithTax", seven);
Console.WriteLine($"[{found.Index}] {found.Instruction}");

Console.WriteLine("-- A pattern: push 100, then divide --");
var pattern = locator.GetPattern(cashier, "WithTax",
    InstructionSpec.Op(CilOpCodes.Ldc_I4_S, "100"),
    InstructionSpec.Op(CilOpCodes.Div));
Console.WriteLine($"starts at index {pattern.StartIndex}");
```

<!-- output -->
```text
-- Calls inside Checkout --
[1] System.Void System.Console::WriteLine(System.String)
[4] System.Int32 Shop.Cashier::Total()
[5] System.Int32 Shop.Cashier::WithTax(System.Int32)
[19] System.Void System.EventHandler::Invoke(System.Object, System.EventArgs)
[22] System.String System.Int32::ToString()
[23] System.String System.String::Concat(System.String, System.String)
-- Strings --
[0] Checking out
[20] Total: 
-- The constant 7 --
[2] IL_0002: ldc.i4.7
-- A pattern: push 100, then divide --
starts at index 4
```

## The building blocks

| Spec | Matches |
|---|---|
| `InstructionSpec.Call(name)` | `call` and `callvirt` |
| `InstructionSpec.NewObj(name)` | object creation |
| `InstructionSpec.LdStr(text)` | a string literal |
| `InstructionSpec.Op(opCode, operand)` | one exact opcode |
| `InstructionSpec.WithMnemonic(name, operand)` | opcode names, wildcards allowed |
| `InstructionSpec.AnyInstruction` | exactly one instruction of any kind |

## Operand text

A method operand looks like `System.Void System.Console::WriteLine(System.String)`. It starts with the return type, so search with a leading `*`: `"*Console::WriteLine*"`. When unsure, print `InstructionSpec.DescribeOperand(instruction)`.

## Patterns are adjacent

A pattern matches neighbouring instructions only. Put one `AnyInstruction` for each instruction you want to skip.

## Try it yourself

Find the instructions in `Checkout` that use the field `_ordersServed`.

<details>
<summary>Solution</summary>

```csharp
var uses = locator.FindInstructions(cashier, "Checkout",
    new InstructionSpec { Operand = "*Cashier::_ordersServed" });   // ldsfld and stsfld
```

</details>

[Next: Your first patch →](09-first-patch.md)
