# 16. Final project

Put the whole course together. Write one tool that, in a copy of `Shop.dll`:

1. makes `IsOpen` return `true`;
2. changes the student discount from 10% to 20% (`total - total / 5`);
3. changes the receipt text to `"Enjoy your coffee"` (it lives in `async` code);
4. fails if any target is missing;
5. verifies the result by **running** it.

Try it before reading the solution.

<details>
<summary>Solution</summary>

<!-- run -->
```csharp
using System.Reflection;
using AsmLocator;
using AsmResolver.PE.DotNet.Cil;

var locator = AssemblyLocator.FromFile("Shop/bin/Release/net10.0/Shop.dll");

// 1. The getter.
locator.EditBody("Shop.Cashier", PropertySpec.ByName("IsOpen"), PropertyAccessor.Get, body =>
{
    body.Instructions.Clear();
    body.Instructions.Add(CilOpCodes.Ldc_I4_1);
    body.Instructions.Add(CilOpCodes.Ret);
});

// 2. 10 is "ldc.i4.s 10"; replace it with "ldc.i4.5".
var ten = new InstructionSpec { Where = i => i.IsLdcI4() && i.GetLdcI4Constant() == 10 };
locator.EditInstructions("Shop.StudentDiscount", "Apply", ten, (body, match) =>
{
    match.Instruction.OpCode = CilOpCodes.Ldc_I4_5;
    match.Instruction.Operand = null;
});

// 3. The async text is in MoveNext of the state machine.
var stateMachine = new TypeSpec
{
    Name = "<PrintReceiptAsync>*",
    DeclaringType = "Shop.Cashier"
};
locator.EditInstructions(stateMachine, "MoveNext", InstructionSpec.LdStr("Receipt printed"),
    (body, match) => match.Instruction.Operand = "Enjoy your coffee");

// 4. Every Edit call above throws MemberNotFoundException if its target is missing.
Directory.CreateDirectory("patched");
locator.Save("patched/Shop.dll");

// 5. Run it.
var assembly = Assembly.LoadFile(Path.GetFullPath("patched/Shop.dll"));
var cashierType = assembly.GetType("Shop.Cashier")!;
var cashier = Activator.CreateInstance(cashierType);
var discountType = assembly.GetType("Shop.StudentDiscount")!;

Console.WriteLine(cashierType.GetProperty("IsOpen")!.GetValue(cashier));
Console.WriteLine(discountType.GetMethod("Apply")!.Invoke(Activator.CreateInstance(discountType), [100]));
Console.WriteLine(await (Task<string>)cashierType.GetMethod("PrintReceiptAsync")!.Invoke(cashier, null)!);
```

<!-- output -->
```text
True
80
Enjoy your coffee
```

</details>

## You finished the course

- Browse the [Cookbook](../articles/cookbook.md) for ready-made recipes.
- Read [Advanced topics](../articles/advanced.md) for performance and thread safety.
- Keep the [Reference](../articles/reference-specs.md) open while you work.
