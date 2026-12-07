using AsmResolver.DotNet;
using AsmResolver.DotNet.Code.Cil;
using AsmResolver.PE.DotNet.Cil;

namespace AsmLocator.Tests;

/// <summary>Backend-specific helpers for the shared tests (AsmResolver flavour).</summary>
internal static class TestBackend
{
    /// <summary>The root namespace of the library under test.</summary>
    public const string Root = "AsmLocator";

    public static CilOpCode Ldarg0 => CilOpCodes.Ldarg_0;

    public static void InsertNop(CilMethodBody body) =>
        body.Instructions.Insert(0, new CilInstruction(CilOpCodes.Nop));

    public static int OffsetOf(CilMethodBody body, int index) => body.Instructions[index].Offset;

    public static string? ReturnTypeName(MethodDefinition method) => method.Signature?.ReturnType.FullName;
}
