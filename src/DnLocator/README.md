# DnLocator

The [dnlib](https://github.com/0xd4d/dnlib) flavour of [AsmLocator](https://github.com/soheil-js/AsmLocator).

Locate, inspect and edit .NET assembly metadata and CIL method bodies with readable specifications
(`TypeSpec`, `MethodSpec`, `InstructionSpec`, ...) instead of nested loops. DnLocator and AsmLocator are
built from the same source; DnLocator works with dnlib objects (`TypeDef`, `MethodDef`, `Instruction`, ...),
AsmLocator with AsmResolver objects.

```csharp
using DnLocator;

var locator = AssemblyLocator.FromFile("MyApp.dll");

var validate = locator.GetMethod(
    "MyApp.Licensing.LicenseValidator",
    MethodSpec.Of("Validate", "System.String") with { IsPublic = true });

locator.EditInstructions(
    "MyApp.Licensing.LicenseValidator",
    MethodSpec.Of("Validate", "System.String"),
    InstructionSpec.LdStr("PRO-"),
    (_, match) => match.Instruction.Operand = "ENT-");

locator.Save("MyApp.patched.dll");
```

The API is identical to AsmLocator; only the namespace (`DnLocator`) and the returned native types differ.
See the [documentation](https://soheil-js.github.io/AsmLocator) for everything else, including the
[differences between the two backends](https://soheil-js.github.io/AsmLocator/articles/dnlib.html).
