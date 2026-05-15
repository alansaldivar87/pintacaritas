namespace Pintacaritas.SharedKernel.UnitTests;

public sealed class ResultTests
{
    [Fact]
    public void Ok_Result_Is_Success()
    {
        var r = Result.Ok();
        r.IsSuccess.Should().BeTrue();
        r.IsFailure.Should().BeFalse();
        r.Error.Should().Be(Error.None);
    }

    [Fact]
    public void Fail_Result_Carries_Error()
    {
        var err = new Error("X", "boom");
        var r = Result.Fail(err);
        r.IsSuccess.Should().BeFalse();
        r.IsFailure.Should().BeTrue();
        r.Error.Should().Be(err);
    }

    [Fact]
    public void Ok_T_Carries_Value()
    {
        var r = Result.Ok(42);
        r.IsSuccess.Should().BeTrue();
        r.Value.Should().Be(42);
    }

    [Fact]
    public void Ok_T_Throws_On_Null_Value()
    {
        var act = () => Result<string>.Ok(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Fail_T_Throws_When_Accessing_Value()
    {
        var r = Result<int>.Fail(new Error("X", "boom"));
        var act = () => _ = r.Value;
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Fail_T_With_None_Error_Throws()
    {
        var act = () => Result<int>.Fail(Error.None);
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Map_Applies_Function_On_Success()
    {
        var r = Result.Ok(2).Map(x => x * 3);
        r.IsSuccess.Should().BeTrue();
        r.Value.Should().Be(6);
    }

    [Fact]
    public void Map_Skips_On_Failure()
    {
        var err = new Error("X", "boom");
        var r = Result<int>.Fail(err).Map(x => x * 3);
        r.IsFailure.Should().BeTrue();
        r.Error.Should().Be(err);
    }

    [Fact]
    public void Map_Throws_On_Null_Mapper()
    {
        var r = Result.Ok(1);
        var act = () => r.Map<int>(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Bind_Composes_Results()
    {
        var r = Result.Ok(2).Bind(x => Result.Ok(x.ToString()));
        r.IsSuccess.Should().BeTrue();
        r.Value.Should().Be("2");
    }

    [Fact]
    public void Bind_Short_Circuits_On_Failure()
    {
        var err = new Error("X", "boom");
        var r = Result<int>.Fail(err).Bind(x => Result.Ok(x.ToString()));
        r.IsFailure.Should().BeTrue();
        r.Error.Should().Be(err);
    }

    [Fact]
    public void Bind_Throws_On_Null_Binder()
    {
        var r = Result.Ok(1);
        var act = () => r.Bind<int>(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Equal_Ok_Results_Are_Equal()
    {
        var a = Result.Ok(5);
        var b = Result.Ok(5);
        a.Should().Be(b);
        (a == b).Should().BeTrue();
        (a != b).Should().BeFalse();
        a.GetHashCode().Should().Be(b.GetHashCode());
    }

    [Fact]
    public void Different_Results_Are_Not_Equal()
    {
        var a = Result.Ok(5);
        var b = Result.Ok(6);
        (a == b).Should().BeFalse();
        (a != b).Should().BeTrue();
    }

    [Fact]
    public void NonGeneric_Equality_Works()
    {
        var a = Result.Ok();
        var b = Result.Ok();
        a.Should().Be(b);
        (a == b).Should().BeTrue();
        (a != b).Should().BeFalse();
        a.GetHashCode().Should().Be(b.GetHashCode());
        a.Equals((object)b).Should().BeTrue();
    }

    [Fact]
    public void Result_Equals_Object_For_Different_Types_Returns_False()
    {
        var a = Result.Ok(1);
        a.Equals("nope").Should().BeFalse();
    }

    [Fact]
    public void NonGeneric_Result_Ok_Of_T_Wraps_Value()
    {
        var r = Result.Ok<string>("hi");
        r.IsSuccess.Should().BeTrue();
        r.Value.Should().Be("hi");
    }

    [Fact]
    public void NonGeneric_Result_Fail_Of_T_Wraps_Error()
    {
        var err = new Error("X", "boom");
        var r = Result.Fail<int>(err);
        r.IsFailure.Should().BeTrue();
        r.Error.Should().Be(err);
    }

    [Fact]
    public void NonGeneric_Result_Equals_NonResult_Returns_False()
    {
        var a = Result.Ok();
        a.Equals(42).Should().BeFalse();
    }

    [Fact]
    public void NonGeneric_Result_Construct_With_Success_True_And_Error_Throws()
    {
        var act = () => _ = Result.Fail(Error.None);
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Currency_Equals_Object_Returns_False_For_NonCurrency()
    {
        Currency.Mxn.Equals("MXN").Should().BeFalse();
    }
}
