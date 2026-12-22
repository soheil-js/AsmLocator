# 14. Testing and AsmResolver

**Goal:** create something new with AsmResolver, then keep your patches tested.

AsmLocator **finds and edits**. To **create** members, use AsmResolver on the same objects.

<!-- run -->
```csharp
using System.Reflection;
using AsmLocator;
using AsmResolver.DotNet;
using AsmResolver.DotNet.Code.Cil;
using AsmResolver.DotNet.Signatures;
using AsmResolver.PE.DotNet.Cil;
using MethodAttributes = AsmResolver.PE.DotNet.Metadata.Tables.MethodAttributes;

var locator = AssemblyLocator.FromFile("Shop/bin/Release/net10.0/Shop.dll");
var module = locator.Module;
var factory = module.CorLibTypeFactory;

// public static int Version() => 2;
var method = new MethodDefinition(
    "Version",
    MethodAttributes.Public | MethodAttributes.Static,
    MethodSignature.CreateStatic(factory.Int32));

var body = new CilMethodBody();
body.Instructions.Add(CilOpCodes.Ldc_I4_2);
body.Instructions.Add(CilOpCodes.Ret);
method.CilMethodBody = body;

locator.EditType("Shop.Cashier", type => type.Methods.Add(method));

Directory.CreateDirectory("patched");
locator.Save("patched/Shop.dll");

var cashier = Assembly.LoadFile(Path.GetFullPath("patched/Shop.dll")).GetType("Shop.Cashier")!;
Console.WriteLine(cashier.GetMethod("Version")!.Invoke(null, null));
```

<!-- output -->
```text
2
```

> [!NOTE]
> Adding a **member** needs no `Refresh()`. Adding or removing a **type** does, because `AssemblyLocator` caches the type list.

## Testing a patch

Put your patch in a method that accepts a locator, so both the tool and the tests can call it:

```csharp
public static class WelcomePatch
{
    public static void Apply(AssemblyLocator locator, TypeSpec type) =>
        locator.EditInstructions(type, "Welcome", InstructionSpec.LdStr("Welcome, "),
            (body, match) => match.Instruction.Operand = "Good morning, ");
}
```

An xUnit test with its own fixture class:

```csharp
public sealed class Fixture
{
    public string Welcome(string name) => "Welcome, " + name;
}

public sealed class WelcomePatchTests
{
    [Fact]
    public void Apply_replaces_the_greeting()
    {
        var locator = AssemblyLocator.FromFile(typeof(Fixture).Assembly.Location);
        TypeSpec type = typeof(Fixture).FullName!;
        WelcomePatch.Apply(locator, type);

        var path = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid():N}.dll");
        try
        {
            locator.Save(path);
            var reloaded = AssemblyLocator.FromBytes(File.ReadAllBytes(path));
            Assert.NotEmpty(reloaded.FindInstructions(type, "Welcome",
                InstructionSpec.LdStr("Good morning, ")));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
```

Assert on operands and calls, not on instruction counts: Debug and Release builds differ.

## Writer options and signing

`locator.Save` uses default settings. To control the writer (preserving tokens, signing), write `locator.Module` with AsmResolver yourself. Editing a strong-named assembly invalidates its signature.

[Next: dnlib with DnLocator →](15-dnlib.md)
