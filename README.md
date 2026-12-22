# AsmLocator

> Locate, inspect and edit .NET assembly metadata and CIL method bodies with readable specifications instead of nested loops.

[![NuGet AsmLocator](https://img.shields.io/nuget/v/AsmLocator?label=AsmLocator)](https://www.nuget.org/packages/AsmLocator)
[![NuGet DnLocator](https://img.shields.io/nuget/v/DnLocator?label=DnLocator)](https://www.nuget.org/packages/DnLocator)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/soheil-js/AsmLocator/blob/main/LICENSE)

**[Read the documentation](https://soheil-js.github.io/AsmLocator)**: tutorial, guides, cookbook and API reference.

## Introduction

AsmLocator is a .NET library for working with compiled assemblies. Instead of writing `foreach` / `if` chains to dig through types, members and IL, you **describe what you are looking for** and the library finds it.

It is a search and editing layer on top of [AsmResolver](https://github.com/Washi1337/AsmResolver), not a replacement for it. Everything it returns is a native AsmResolver object, and the underlying module is always available through `locator.Module`.

If your project uses [dnlib](https://github.com/0xd4d/dnlib), use **DnLocator**. It is built from the same source code and offers the same API.

## How it works

1. **Load** a module from a file or a byte array, or wrap a module you already have.
2. **Describe** the target with specification objects such as `TypeSpec`, `MethodSpec` and `InstructionSpec`. Only the properties you set are checked, and all of them must match.
3. **Query** with the method that fits your intent:

   | Method | Result |
   |---|---|
   | `FindX` | The first match, or `null` |
   | `FindXs` | All matches |
   | `GetX` | Exactly one match, otherwise `MemberNotFoundException` |
   | `EditX` | Applies your callback to the target |

4. **Edit** the returned objects directly or through the `Edit` helpers.
5. **Save** the result to a new file.

`X` stands for the kind of target. Not every kind offers all four forms; see the [API reference](https://soheil-js.github.io/AsmLocator) for the exact members. CIL queries first require the type and method specifications to resolve to a single method.

## Features

- **Wide search coverage:** types, nested types, fields, properties, events, methods, accessors, parameters, local variables and CIL instructions.
- **Rich specifications:** filter by name, signature, modifiers, attributes, base type, interfaces, method body content or a custom predicate.
- **Flexible string matching:** exact, wildcard (`*`, `?`), regular expression or predicate.
- **IL pattern search:** find contiguous instruction sequences, with their positions in the method body.
- **Safe lookups:** `GetX` refuses to guess when a target is missing or ambiguous.
- **Convenient editing:** instruction offsets are recalculated after body edits, and `EditInstructions` processes matches from last to first.
- **Two backends:** AsmResolver (`AsmLocator`) or dnlib (`DnLocator`), with key differences between them normalized.

> The editing helpers do not validate your IL. Stack balance, branch targets and exception handler boundaries remain your responsibility, so always test the saved assembly.

## Installation

Requires .NET 10.

```bash
dotnet add package AsmLocator   # AsmResolver backend
# or
dotnet add package DnLocator    # dnlib backend
```

## Example

```csharp
using AsmLocator;   // or: using DnLocator;

var locator = AssemblyLocator.FromFile("Sample.dll");

// "Which calls to Console.WriteLine are inside Greeter.Greet?"
var calls = locator.FindInstructions(
    TypeSpec.ByFullName("Sample.Greeter"),
    MethodSpec.ByName("Greet"),
    InstructionSpec.Call("*Console::WriteLine*"));

foreach (var call in calls)
    Console.WriteLine($"IL_{call.Instruction.Offset:X4}: {call.Instruction}");
```

For more, see the [documentation](https://soheil-js.github.io/AsmLocator).

## Credits

- [AsmResolver](https://github.com/Washi1337/AsmResolver)
- [dnlib](https://github.com/0xd4d/dnlib)

## License

[MIT](https://github.com/soheil-js/AsmLocator/blob/main/LICENSE)