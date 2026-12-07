namespace AsmLocator.Tests;

/// <summary>
/// Tests for behaviour that differs between the underlying libraries and that the backend adapters
/// must normalize: the implicit <c>this</c> parameter, nested type names and branch operands.
/// The same tests run against AsmLocator (AsmResolver) and DnLocator (dnlib).
/// </summary>
public sealed class BackendParityTests
{
    private static readonly TypeSpec Fixture = TypeSpec.ByFullName("AsmLocator.Tests.CilFixture");

    private static AssemblyLocator Load() =>
        AssemblyLocator.FromFile(typeof(CilFixture).Assembly.Location);

    [Fact]
    public void ParameterCount_ExcludesTheImplicitThis()
    {
        var locator = Load();

        var method = locator.GetMethod(Fixture, MethodSpec.ByName("Combine") with { ParameterCount = 2 });

        Assert.Equal("Combine", method.Name);
        Assert.Null(locator.FindMethod(Fixture, MethodSpec.ByName("Combine") with { ParameterCount = 3 }));
    }

    [Fact]
    public void MethodSpecOf_MatchesInstanceMethodParametersInOrder()
    {
        var locator = Load();

        var method = locator.GetMethod(Fixture, MethodSpec.Of("Combine", "System.String", "System.Int32"));

        Assert.Equal("Combine", method.Name);
        Assert.Null(locator.FindMethod(Fixture, MethodSpec.Of("Combine", "System.Int32", "System.String")));
        Assert.Null(locator.FindMethod(Fixture, MethodSpec.Of("Combine", "System.String")));
    }

    [Fact]
    public void ParameterSpecAt_IsZeroBasedAndIgnoresThis()
    {
        var locator = Load();
        var combine = MethodSpec.ByName("Combine");

        var first = locator.GetParameter(Fixture, combine, ParameterSpec.At(0));
        var second = locator.GetParameter(Fixture, combine, ParameterSpec.At(1));

        Assert.Equal("a", first.Name);
        Assert.Equal("b", second.Name);
        Assert.Equal(2, locator.FindParameters(Fixture, combine, ParameterSpec.Named("*")).Count());
    }

    [Fact]
    public void ReturnType_IsMatchedByFullName()
    {
        var locator = Load();

        Assert.NotNull(locator.FindMethod(Fixture, MethodSpec.ByName("Combine") with { ReturnType = "System.String" }));
        Assert.Null(locator.FindMethod(Fixture, MethodSpec.ByName("Combine") with { ReturnType = "System.Int32" }));
    }

    [Fact]
    public void NestedTypes_UsePlusAsSeparatorInFullName()
    {
        var locator = Load();

        Assert.NotNull(locator.FindType(TypeSpec.ByFullName("AsmLocator.Tests.CilFixture+Nested")));
        Assert.NotNull(locator.FindType(TypeSpec.ByFullName("AsmLocator.Tests.CilFixture+Nested+Deep")));
        Assert.Null(locator.FindType(TypeSpec.ByFullName("AsmLocator.Tests.CilFixture/Nested")));
    }

    [Fact]
    public void NestedTypeSpec_MatchesThroughItsDeclaringType()
    {
        var locator = Load();

        var deep = locator.GetType(TypeSpec.NestedIn(TypeSpec.NestedIn(Fixture, "Nested"), "Deep"));

        Assert.Equal("Deep", deep.Name?.ToString());
    }

    [Fact]
    public void BaseType_IsMatchedByFullName()
    {
        var locator = Load();

        Assert.NotNull(locator.FindType(Fixture with { BaseType = "System.Object" }));
        Assert.Null(locator.FindType(Fixture with { BaseType = "System.ValueType" }));
    }

    [Fact]
    public void BranchOperands_AreDescribedAsLabels()
    {
        var locator = Load();

        var branches = locator.FindInstructions(
            Fixture,
            MethodSpec.ByName("IsPositive"),
            InstructionSpec.WithMnemonic("b*", "IL_*"));

        Assert.NotEmpty(branches);
    }

    [Fact]
    public void StringOperands_AreMatchedByTheirLiteralValue()
    {
        var locator = Load();

        var match = locator.GetInstruction(
            Fixture, MethodSpec.ByName("GetGreeting"), InstructionSpec.LdStr("old"));

        Assert.Equal("old", InstructionSpec.DescribeOperand(match.Instruction));
    }
}
