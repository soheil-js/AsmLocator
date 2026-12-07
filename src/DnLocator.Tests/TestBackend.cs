using dnlib.DotNet;
using dnlib.DotNet.Emit;

namespace AsmLocator.Tests;

/// <summary>Backend-specific helpers for the shared tests (dnlib flavour).</summary>
internal static class TestBackend
{
    /// <summary>The root namespace of the library under test.</summary>
    public const string Root = "DnLocator";

    public static OpCode Ldarg0 => OpCodes.Ldarg_0;

    public static void InsertNop(CilBody body) => body.Instructions.Insert(0, new Instruction(OpCodes.Nop));

    public static int OffsetOf(CilBody body, int index) => (int)body.Instructions[index].Offset;

    public static string? ReturnTypeName(MethodDef method) => method.MethodSig?.RetType?.FullName;
}
