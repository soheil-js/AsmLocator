# 7. Reading CIL

**Goal:** understand the instructions of a method.

<!-- run -->
```csharp
using AsmLocator;

var locator = AssemblyLocator.FromFile("Shop/bin/Release/net10.0/Shop.dll");

var body = locator.GetBody("Shop.Cashier", "WithTax");
foreach (var instruction in body.Instructions)
    Console.WriteLine(instruction);
```

<!-- output -->
```text
IL_0000: ldarg.1
IL_0001: ldarg.1
IL_0002: ldc.i4.7
IL_0003: mul
IL_0004: ldc.i4.s 100
IL_0006: div
IL_0007: add
IL_0008: ret
```

## The stack machine

CIL keeps temporary values on a **stack**. Instructions push values and pop them. For `amount + amount * 7 / 100` with `amount = 200`:

| Instruction | Stack after it |
|---|---|
| `ldarg.1` (push `amount`) | 200 |
| `ldarg.1` | 200, 200 |
| `ldc.i4.7` (push 7) | 200, 200, 7 |
| `mul` | 200, 1400 |
| `ldc.i4.s 100` | 200, 1400, 100 |
| `div` | 200, 14 |
| `add` | 214 |
| `ret` (return the top value) | empty |

`ldarg.0` is `this` in an instance method, so `amount` is `ldarg.1`.

## Opcode and operand

An instruction is an **opcode** (what to do) and sometimes an **operand** (with what). `ldc.i4.s 100` has the operand 100. `ldc.i4.7` has **none**: the 7 is part of the opcode. This matters when you search.

## The rule you will need for editing

When `ret` runs, the stack must hold exactly the return value, or nothing for a `void` method. Every path through a method must keep the stack consistent.

## Try it yourself

Print the instructions of `Welcome`. Which instruction loads the text, and which method joins it with the name?

<details>
<summary>Solution</summary>

`ldstr "Welcome, "` loads the text, and a `call` to `System.String::Concat` joins the two strings.

</details>

[Next: Searching instructions →](08-searching-il.md)
