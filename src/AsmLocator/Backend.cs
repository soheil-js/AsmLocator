// Backend adapter: AsmResolver.
// The files under src/Shared are compiled into both AsmLocator (this backend) and DnLocator (dnlib).
// Everything that differs between the two libraries is isolated in the Compat class below.

global using AsmResolver.DotNet;
global using AsmResolver.DotNet.Code.Cil;
global using AsmResolver.DotNet.Collections;
global using AsmResolver.PE.DotNet.Cil;

using System.Globalization;

namespace AsmLocator;

/// <summary>Adapts the AsmResolver object model to the library-neutral shared code.</summary>
internal static class Compat
{
    // ---------- Module ----------

    public static ModuleDefinition LoadFile(string path) => ModuleDefinition.FromFile(path);

    public static ModuleDefinition LoadBytes(byte[] data) => ModuleDefinition.FromBytes(data);

    public static IEnumerable<TypeDefinition> GetAllTypes(ModuleDefinition module) => module.GetAllTypes();

    public static void Write(ModuleDefinition module, string path) => module.Write(path);

    // ---------- Types ----------

    public static string? FullName(TypeDefinition type) => type.FullName;

    public static string? BaseTypeName(TypeDefinition type) => type.BaseType?.FullName;

    public static IEnumerable<string?> InterfaceNames(TypeDefinition type) =>
        type.Interfaces.Select(i => i.Interface?.FullName);

    public static IEnumerable<string?> AttributeTypeNames(IHasCustomAttribute owner) =>
        owner.CustomAttributes.Select(a => a.Constructor?.DeclaringType?.FullName);

    // ---------- Methods and parameters ----------

    /// <summary>Gets the declared parameters, excluding the implicit <c>this</c> reference.</summary>
    public static IReadOnlyList<Parameter> Parameters(MethodDefinition method) => method.Parameters.ToArray();

    /// <summary>Gets the zero-based index of a parameter, not counting the implicit <c>this</c> reference.</summary>
    public static int ParameterIndex(Parameter parameter) => parameter.Index;

    public static string? ParameterTypeName(Parameter parameter) => parameter.ParameterType.FullName;

    public static bool ParameterHasAttribute(Parameter parameter, StringMatcher matcher) =>
        parameter.Definition is not null && parameter.Definition.HasAttribute(matcher);

    public static string? ReturnTypeName(MethodDefinition method) => method.Signature?.ReturnType.FullName;

    public static CilMethodBody? GetBody(MethodDefinition method) => method.CilMethodBody;

    // ---------- Fields, properties, events ----------

    public static string? FieldTypeName(FieldDefinition field) => field.Signature?.FieldType.FullName;

    public static string? PropertyTypeName(PropertyDefinition property) => property.Signature?.ReturnType.FullName;

    public static string? EventTypeName(EventDefinition ev) => ev.EventType?.FullName;

    public static MethodDefinition? FireMethod(EventDefinition ev) => ev.FireMethod;

    // ---------- CIL ----------

    public static IEnumerable<CilLocalVariable> Locals(CilMethodBody body) => body.LocalVariables;

    public static string? LocalTypeName(CilLocalVariable local) => local.VariableType.FullName;

    public static void CalculateOffsets(CilMethodBody body) => body.Instructions.CalculateOffsets();

    public static string Mnemonic(CilInstruction instruction) => instruction.OpCode.Mnemonic;

    public static int Offset(CilInstruction instruction) => instruction.Offset;

    public static string? DescribeOperand(CilInstruction instruction)
    {
        var operand = instruction.Operand;

        if (operand is null) return null;
        if (operand is string s) return s;
        if (operand is IMemberDescriptor member) return member.FullName;
        if (operand is ITypeDescriptor type) return type.FullName;
        if (operand is CilLocalVariable local) return $"V_{local.Index}";
        if (operand is Parameter p) return p.Name;
        if (operand is ICilLabel label) return $"IL_{label.Offset:X4}";
        if (operand is IEnumerable<ICilLabel> labels)
            return string.Join(",", labels.Select(l => $"IL_{l.Offset:X4}"));

        return Convert.ToString(operand, CultureInfo.InvariantCulture);
    }
}
