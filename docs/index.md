# AsmLocator documentation

AsmLocator is a .NET library for **finding, inspecting and editing** parts of compiled .NET assemblies — types, fields, properties, events, methods, parameters, local variables and individual CIL instructions — by *describing what you are looking for* instead of writing nested loops.

It is built on top of [AsmResolver](https://github.com/Washi1337/AsmResolver), so everything AsmLocator returns is a normal AsmResolver object that you can keep working with. If you use [dnlib](https://github.com/0xd4d/dnlib) instead, the same library is available as **DnLocator** — see [Using dnlib](articles/dnlib.md).

```csharp
using AsmLocator;

var locator = AssemblyLocator.FromFile("Sample.dll");

// "Which calls to Console.WriteLine are inside Greeter.Greet?"
var calls = locator.FindInstructions(
    TypeSpec.ByFullName("Sample.Greeter"),
    MethodSpec.ByName("Greet"),
    InstructionSpec.Call("*Console::WriteLine*"));

foreach (var call in calls)
    Console.WriteLine($"IL_{call.Instruction.Offset:X4}: {call.Instruction}");
```

## Where do I start?

| You are... | Read this |
|---|---|
| New to assemblies or IL | [Tutorial](tutorial/index.md), from lesson 1 |
| Comfortable with C#, new to AsmLocator | [Quick start](articles/getting-started.md), then [Tutorial lesson 6](tutorial/06-find-get-errors.md) onwards (lesson 2 sets up the practice project) |
| Looking for a specific task | [Cookbook](articles/cookbook.md) |
| Hitting an error | [Troubleshooting](articles/troubleshooting.md) |
| Looking up exact names | [Specification reference](articles/reference-specs.md), [Locator reference](articles/reference-locator.md), [API reference](api/toc.yml) |

## How the documentation is organized

- **[Tutorial](tutorial/index.md)** — a 16-lesson course from beginner to advanced, with exercises.
- **Guide** — topic by topic: [specifications](articles/specifications.md), [string matching](articles/string-matching.md), [lookup rules](articles/lookup-semantics.md), [members](articles/searching-members.md), [CIL search](articles/cil-search.md), [editing](articles/editing.md), [dnlib](articles/dnlib.md) and more.
- **Reference** — compact tables of every spec, method and term.

## The core workflow in five lines

1. Load a module with `AssemblyLocator.FromFile` or `AssemblyLocator.FromBytes`.
2. Describe what you want with specification objects (`TypeSpec`, `MethodSpec`, ...).
3. Ask with `FindX` (first or `null`), `FindXs` (all) or `GetX` (exactly one).
4. Inspect or edit the returned AsmResolver objects.
5. `Save` to a **new** file and verify it.
