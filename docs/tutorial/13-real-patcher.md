# 13. Building a real patcher

**Goal:** a tool that is safe to run on a build output, including twice.

A good patcher:

1. declares its targets in one place;
2. fails loudly when a target is missing;
3. detects that a file is already patched;
4. offers a dry run;
5. never overwrites its input;
6. verifies what it wrote;
7. returns an exit code that scripts can check.

<!-- run -->
```csharp
using AsmLocator;

const string OldText = "Welcome, ";
const string NewText = "Good morning, ";

TypeSpec cashier = "Shop.Cashier";
MethodSpec welcome = MethodSpec.Of("Welcome", "System.String");

string input  = args.ElementAtOrDefault(0) ?? "Shop/bin/Release/net10.0/Shop.dll";
string output = args.ElementAtOrDefault(1) ?? "patched/Shop.dll";
bool dryRun   = args.Contains("--dry-run");

if (Path.GetFullPath(input) == Path.GetFullPath(output))
{
    Console.Error.WriteLine("Output must differ from input.");
    return 2;
}

try
{
    var locator = AssemblyLocator.FromBytes(File.ReadAllBytes(input));

    if (locator.FindInstructions(cashier, welcome, InstructionSpec.LdStr(NewText)).Count > 0)
    {
        Console.WriteLine("Already patched.");
        return 0;
    }

    var target = locator.GetInstruction(cashier, welcome, InstructionSpec.LdStr(OldText));
    Console.WriteLine($"Target found at index {target.Index}.");

    if (dryRun)
    {
        Console.WriteLine("Dry run: nothing written.");
        return 0;
    }

    target.Instruction.Operand = NewText;

    Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(output))!);
    locator.Save(output);

    var check = AssemblyLocator.FromBytes(File.ReadAllBytes(output));
    check.GetInstruction(cashier, welcome, InstructionSpec.LdStr(NewText));

    Console.WriteLine("Patched and verified.");
    return 0;
}
catch (Exception ex) when (ex is MemberNotFoundException or BadImageFormatException or IOException)
{
    Console.Error.WriteLine($"Patch failed: {ex.Message}");
    return 1;
}
```

<!-- output -->
```text
Target found at index 0.
Patched and verified.
```

Run it with arguments after `--`:

```bash
dotnet run --project Lab -- Shop/bin/Release/net10.0/Shop.dll patched/Shop.dll --dry-run
```

Changing only an operand does not need offset recalculation by you, because the instruction keeps its size. For structural edits, use `EditBody` or `EditInstructions`, which recalculate offsets.

## Try it yourself

Process every `.dll` in a folder and report `patched`, `already patched` or `skipped` for each.

<details>
<summary>Hint</summary>

Move the `try` block into a method that takes one input path, then call it from `Directory.EnumerateFiles(folder, "*.dll")`. The [Cookbook](../articles/cookbook.md#apply-a-patch-to-many-files) has a complete loop.

</details>

[Next: Testing and AsmResolver →](14-testing-asmresolver.md)
