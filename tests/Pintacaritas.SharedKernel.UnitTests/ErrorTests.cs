namespace Pintacaritas.SharedKernel.UnitTests;

public sealed class ErrorTests
{
    [Fact]
    public void None_Is_Empty_Code_And_Message()
    {
        Error.None.Code.Should().BeEmpty();
        Error.None.Message.Should().BeEmpty();
    }

    [Fact]
    public void Two_Errors_With_Same_Values_Are_Equal()
    {
        var a = new Error("X", "Y");
        var b = new Error("X", "Y");
        a.Should().Be(b);
    }

    [Theory]
    [InlineData(ErrorType.NotFound)]
    [InlineData(ErrorType.Validation)]
    [InlineData(ErrorType.Conflict)]
    [InlineData(ErrorType.Unauthorized)]
    public void Factory_Methods_Set_Correct_Type(ErrorType type)
    {
        var err = type switch
        {
            ErrorType.NotFound => Error.NotFound("c", "m"),
            ErrorType.Validation => Error.Validation("c", "m"),
            ErrorType.Conflict => Error.Conflict("c", "m"),
            ErrorType.Unauthorized => Error.Unauthorized("c", "m"),
            _ => throw new ArgumentOutOfRangeException(nameof(type)),
        };

        err.Type.Should().Be(type);
        err.Code.Should().Be("c");
        err.Message.Should().Be("m");
    }

    [Fact]
    public void Default_Constructor_Has_Failure_Type()
    {
        var e = new Error("c", "m");
        e.Type.Should().Be(ErrorType.Failure);
    }
}
