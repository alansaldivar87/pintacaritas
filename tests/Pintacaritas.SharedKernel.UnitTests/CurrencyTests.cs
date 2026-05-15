namespace Pintacaritas.SharedKernel.UnitTests;

public sealed class CurrencyTests
{
    [Theory]
    [InlineData("MXN")]
    [InlineData("usd")]
    [InlineData("Eur")]
    public void FromCode_Recognizes_Known_Codes_Case_Insensitive(string code)
    {
        var c = Currency.FromCode(code);
        c.Code.Should().Be(code.ToUpperInvariant());
    }

    [Fact]
    public void FromCode_Throws_On_Unknown()
    {
        var act = () => Currency.FromCode("ZZZ");
        act.Should().Throw<ArgumentException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void FromCode_Throws_On_Null_Or_Whitespace(string? code)
    {
        var act = () => Currency.FromCode(code!);
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void Same_Code_Currencies_Are_Equal()
    {
        Currency.Mxn.Should().Be(Currency.FromCode("MXN"));
        (Currency.Usd == Currency.FromCode("usd")).Should().BeTrue();
    }

    [Fact]
    public void Different_Currencies_Are_Not_Equal()
    {
        (Currency.Mxn == Currency.Usd).Should().BeFalse();
        (Currency.Mxn != Currency.Usd).Should().BeTrue();
    }

    [Fact]
    public void ToString_Returns_Code()
    {
        Currency.Mxn.ToString().Should().Be("MXN");
    }
}
