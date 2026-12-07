// Backend adapter: dnlib.
// The files under src/Shared are compiled into both AsmLocator (AsmResolver) and DnLocator (this backend).
// The aliases below let the shared code use one set of names; everything whose behaviour differs
// between the two libraries is isolated in the Compat class.

global using dnlib.DotNet;
global using CilCode = dnlib.DotNet.Emit.Code;
global using CilInstruction = dnlib.DotNet.Emit.Instruction;
global using CilLocalVariable = dnlib.DotNet.Emit.Local;
global using CilMethodBody = dnlib.DotNet.Emit.CilBody;
global using CilOpCode = dnlib.DotNet.Emit.OpCode;
global using EventDefinition = dnlib.DotNet.EventDef;
global using FieldDefinition = dnlib.DotNet.FieldDef;
global using MethodDefinition = dnlib.DotNet.MethodDef;
global using ModuleDefinition = dnlib.DotNet.ModuleDef;
global using PropertyDefinition = dnlib.DotNet.PropertyDef;
global using TypeDefinition = dnlib.DotNet.TypeDef;

using System.Globalization;

namespace DnLocator;

/// <summary>Adapts the dnlib object model to the library-neutral shared code.</summary>
internal static class Compat
{
    // dnlib separates nested types with '/', AsmResolver (and reflection) with '+'.
    // Names are normalized to '+' so that one set of specifications works with both backends.
    private static string? Norm(string? name) => name?.Replace('/', '+');

    // ---------- Module ----------

    public static ModuleDefinition LoadFile(string path)
    {
        // Read into memory so that the file is not kept locked, like AsmResolver's FromFile.
        var module = ModuleDefMD.Load(File.ReadAllBytes(path), ModuleDefinition.CreateModuleContext());
        module.Location = Path.GetFullPath(path);
        return module;
    }

    public static ModuleDefinition LoadBytes(byte[] data) => ModuleDefMD.Load(data, ModuleDefinition.CreateModuleContext());

    public static IEnumerable<TypeDefinition> GetAllTypes(ModuleDefinition module) => module.GetTypes();

    public static void Write(ModuleDefinition module, string path) => module.Write(path);

    // ---------- Types ----------

    public static string? FullName(TypeDefinition type) => Norm(type.FullName);

    public static string? BaseTypeName(TypeDefinition type) => Norm(type.BaseType?.FullName);

    public static IEnumerable<string?> InterfaceNames(TypeDefinition type) =>
        type.Interfaces.Select(i => Norm(i.Interface?.FullName));

    public static IEnumerable<string?> AttributeTypeNames(IHasCustomAttribute owner) =>
        owner.CustomAttributes.Select(a => Norm(a.AttributeType?.FullName));

    // ---------- Methods and parameters ----------

    /// <summary>
    /// Gets the declared parameters. dnlib includes the implicit <c>this</c> reference in
    /// <c>MethodDef.Parameters</c>; it is removed here to match the AsmResolver semantics.
    /// </summary>
    public static IReadOnlyList<Parameter> Parameters(MethodDefinition method) =>
        method.Parameters.Where(p => !p.IsHiddenThisParameter).ToArray();

    /// <summary>Gets the zero-based index of a parameter in the method signature (not counting <c>this</c>).</summary>
    public static int ParameterIndex(Parameter parameter) => parameter.MethodSigIndex;

    public static string? ParameterTypeName(Parameter parameter) => Norm(parameter.Type?.FullName);

    public static bool ParameterHasAttribute(Parameter parameter, StringMatcher matcher) =>
        parameter.ParamDef is not null && parameter.ParamDef.HasAttribute(matcher);

    public static string? ReturnTypeName(MethodDefinition method) => Norm(method.MethodSig?.RetType?.FullName);

    public static CilMethodBody? GetBody(MethodDefinition method) => method.Body;

    // ---------- Fields, properties, events ----------

    public static string? FieldTypeName(FieldDefinition field) => Norm(field.FieldType?.FullName);

    public static string? PropertyTypeName(PropertyDefinition property) => Norm(property.PropertySig?.RetType?.FullName);

    public static string? EventTypeName(EventDefinition ev) => Norm(ev.EventType?.FullName);

    public static MethodDefinition? FireMethod(EventDefinition ev) => ev.InvokeMethod;

    // ---------- CIL ----------

    public static IEnumerable<CilLocalVariable> Locals(CilMethodBody body) => body.Variables;

    public static string? LocalTypeName(CilLocalVariable local) => Norm(local.Type?.FullName);

    public static void CalculateOffsets(CilMethodBody body) => body.UpdateInstructionOffsets();

    public static string Mnemonic(CilInstruction instruction) => instruction.OpCode.Name;

    public static int Offset(CilInstruction instruction) => (int)instruction.Offset;

    public static string? DescribeOperand(CilInstruction instruction)
    {
        var operand = instruction.Operand;

        if (operand is null) return null;
        if (operand is string s) return s;
        if (operand is IFullName named) return Norm(named.FullName);
        if (operand is CilLocalVariable local) return $"V_{local.Index}";
        if (operand is Parameter p) return p.Name;
        if (operand is CilInstruction target) return Label(target);
        if (operand is IEnumerable<CilInstruction?> targets)
            return string.Join(",", targets.Select(Label));

        return Convert.ToString(operand, CultureInfo.InvariantCulture);
    }

    // dnlib branch operands are instructions (null when the metadata points into the middle of an instruction).
    private static string Label(CilInstruction? target) =>
        target is null ? "IL_????" : $"IL_{target.Offset:X4}";
}
