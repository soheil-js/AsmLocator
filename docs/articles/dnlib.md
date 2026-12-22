# Using dnlib (DnLocator)

AsmLocator is built on [AsmResolver](https://github.com/Washi1337/AsmResolver). If your project uses [dnlib](https://github.com/0xd4d/dnlib), install **DnLocator** instead. Both packages are compiled from the **same source files** (`src/Shared`), so they share every specification, every `Find` / `Get` / `Edit` rule and the same test suite.

| | AsmLocator | DnLocator |
|---|---|---|
| NuGet package | `AsmLocator` | `DnLocator` |
| Namespace | `AsmLocator` | `DnLocator` |
| Built on | AsmResolver.DotNet | dnlib |
| Module / type | `ModuleDefinition` / `TypeDefinition` | `ModuleDef` / `TypeDef` |
| Method / field | `MethodDefinition` / `FieldDefinition` | `MethodDef` / `FieldDef` |
| Property / event | `PropertyDefinition` / `EventDefinition` | `PropertyDef` / `EventDef` |
| Body / instruction / local | `CilMethodBody` / `CilInstruction` / `CilLocalVariable` | `CilBody` / `Instruction` / `Local` |

## Switching between the two

Change the package and the `using` directive; the rest of your specifications stay the same.

```csharp
using DnLocator;   // was: using AsmLocator;

var locator = AssemblyLocator.FromFile("MyApp.dll");

locator.EditInstructions(
    "MyApp.Licensing.LicenseValidator",
    MethodSpec.Of("Validate", "System.String"),
    InstructionSpec.LdStr("PRO-"),
    (body, match) => match.Instruction.Operand = "ENT-");

locator.Save("MyApp.patched.dll");
```

Only code that touches the returned objects (`locator.Module`, `MethodDef`, `Instruction`, ...) is written against the native library, exactly as with AsmResolver.

## What DnLocator normalizes for you

The two libraries disagree on a few details that would otherwise make the same specification match different things. DnLocator hides these so results are the same with either backend:

- **The implicit `this` parameter.** dnlib lists `this` as parameter 0 of instance methods; AsmResolver does not. `ParameterCount`, `MethodSpec.Of(...)` and `ParameterSpec.At(n)` always count only the declared parameters, starting at 0.
- **Nested type names.** dnlib writes `Outer/Inner`; AsmResolver and reflection write `Outer+Inner`. DnLocator normalizes names to `+`, including type names that appear in signatures and instruction operands.
- **Branch operands.** dnlib stores a branch target as an `Instruction`; AsmResolver uses a label. Both are described as `IL_XXXX` (and `switch` targets as a comma-separated list).
- **Offsets.** `InstructionSpec.Offset` is an `int` in both; dnlib's `uint` offsets are converted.
- **Offset recalculation after edits.** `EditBody` and `EditInstructions` recalculate offsets for you (`UpdateInstructionOffsets` in dnlib).

These behaviours are covered by tests that run against both backends.

## What is not normalized

- **Native members inside `Where`.** Normalization applies to spec properties only. In a predicate, dnlib's `method.Parameters` still **includes the hidden `this`**: an instance method with one declared parameter has `Parameters.Count == 2`. Prefer `ParameterCount`, or use `method.MethodSig.Params.Count`.
- **Native objects in callbacks and predicates.** `Where(...)` predicates, `EditBody` callbacks and results are dnlib types, so creating instructions looks like dnlib code (`Instruction.Create(OpCodes.Nop)`), not AsmResolver code.
- **`FullName` formatting of complex types.** Simple names, members and wildcards such as `*System.Console::WriteLine*` behave the same. For generic instantiations, arrays and by-ref types the two libraries may format names slightly differently, so patterns on those are worth testing against the backend you use.
- **Saving.** `Save` uses dnlib's managed module writer (`ModuleDef.Write`). For special cases (for example mixed-mode modules) use `locator.Module` with dnlib's own writer options.
- **Loading.** `FromFile` reads the file into memory, so the file is not kept locked and can be overwritten after loading.

## Saving with writer options

DnLocator adds a `Save` overload that accepts dnlib's `ModuleWriterOptions` (version 1.0.1 and later):

```csharp
using dnlib.DotNet.Writer;

var options = new ModuleWriterOptions(locator.Module);
options.MetadataOptions.Flags |= MetadataFlags.PreserveAll;   // keep metadata tokens and heaps
locator.Save("MyApp.patched.dll", options);
```

## For contributors: how the code is shared

```text
src/
  Shared/         library-neutral code: specs, matchers, locator, extensions
  AsmLocator/     Backend.cs (AsmResolver adapter) + AsmLocator.csproj
  DnLocator/      Backend.cs (dnlib adapter)       + DnLocator.csproj
  Tests.Shared/   tests compiled into both test projects
  AsmLocator.Tests/ DnLocator.Tests/   TestBackend.cs per backend + project file
```

- Shared files declare their namespace with `#if DNLOCATOR` (`DnLocator` vs `AsmLocator`).
- Each `Backend.cs` provides the type aliases (`TypeDefinition`, `CilInstruction`, ...) and an internal `Compat` class. **Any member access that differs between the libraries belongs in `Compat`**, never in shared code.
- When you add a feature, write it once in `Shared`; if it needs a library member, add a method to both `Compat` classes and a test to `Tests.Shared`.
