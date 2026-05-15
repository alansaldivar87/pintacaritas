namespace Pintacaritas.SharedKernel.UnitTests;

public sealed class GuardTests
{
    [Fact]
    public void AgainstNull_Returns_Value_When_Not_Null()
    {
        var s = "hi";
        Guard.AgainstNull(s).Should().Be("hi");
    }

    [Fact]
    public void AgainstNull_Throws_On_Null()
    {
        var act = () => Guard.AgainstNull<string>(null);
        act.Should().Throw<ArgumentNullException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    public void AgainstNullOrEmpty_Throws_On_Null_Or_Empty(string? value)
    {
        var act = () => Guard.AgainstNullOrEmpty(value);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void AgainstNullOrEmpty_Returns_Value()
    {
        Guard.AgainstNullOrEmpty("x").Should().Be("x");
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    [InlineData(null)]
    public void AgainstNullOrWhiteSpace_Throws(string? value)
    {
        var act = () => Guard.AgainstNullOrWhiteSpace(value);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void AgainstNullOrWhiteSpace_Returns_Value()
    {
        Guard.AgainstNullOrWhiteSpace("x").Should().Be("x");
    }

    [Fact]
    public void AgainstNegative_Decimal_Throws_On_Negative()
    {
        var act = () => Guard.AgainstNegative(-1m);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void AgainstNegative_Decimal_Accepts_NonNegative(int v)
    {
        Guard.AgainstNegative((decimal)v).Should().Be(v);
    }

    [Fact]
    public void AgainstNegative_Int_Throws_On_Negative()
    {
        var act = () => Guard.AgainstNegative(-1);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(7)]
    public void AgainstNegative_Int_Accepts_NonNegative(int v)
    {
        Guard.AgainstNegative(v).Should().Be(v);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void AgainstNegativeOrZero_Decimal_Throws(int v)
    {
        var act = () => Guard.AgainstNegativeOrZero((decimal)v);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void AgainstNegativeOrZero_Decimal_Accepts_Positive()
    {
        Guard.AgainstNegativeOrZero(1.5m).Should().Be(1.5m);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void AgainstNegativeOrZero_Int_Throws(int v)
    {
        var act = () => Guard.AgainstNegativeOrZero(v);
        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Fact]
    public void AgainstNegativeOrZero_Int_Accepts_Positive()
    {
        Guard.AgainstNegativeOrZero(3).Should().Be(3);
    }
}
