namespace Pintacaritas.SharedKernel.UnitTests;

public sealed class MoneyTests
{
    [Fact]
    public void Constructor_Rounds_To_Two_Decimals_Banker_Rounding()
    {
        new Money(10.005m, Currency.Mxn).Amount.Should().Be(10.00m);
        new Money(10.015m, Currency.Mxn).Amount.Should().Be(10.02m);
    }

    [Fact]
    public void Constructor_Throws_On_Null_Currency()
    {
        var act = () => new Money(1m, null!);
        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Zero_Returns_Zero_Amount()
    {
        Money.Zero(Currency.Mxn).Amount.Should().Be(0m);
    }

    [Fact]
    public void Add_Sums_Amounts_Of_Same_Currency()
    {
        var a = new Money(10m, Currency.Mxn);
        var b = new Money(5.5m, Currency.Mxn);
        (a + b).Should().Be(new Money(15.5m, Currency.Mxn));
    }

    [Fact]
    public void Add_Throws_On_Different_Currencies()
    {
        var a = new Money(10m, Currency.Mxn);
        var b = new Money(5m, Currency.Usd);
        var act = () => a.Add(b);
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Subtract_Diff_Of_Same_Currency()
    {
        var a = new Money(10m, Currency.Mxn);
        var b = new Money(3m, Currency.Mxn);
        (a - b).Should().Be(new Money(7m, Currency.Mxn));
    }

    [Fact]
    public void Subtract_Throws_On_Different_Currencies()
    {
        var a = new Money(10m, Currency.Mxn);
        var b = new Money(5m, Currency.Usd);
        var act = () => a.Subtract(b);
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Multiply_Scales_Amount()
    {
        (new Money(2.5m, Currency.Mxn) * 4m).Should().Be(new Money(10m, Currency.Mxn));
    }

    [Fact]
    public void Comparison_Operators_Use_Amount_Within_Same_Currency()
    {
        var lo = new Money(1m, Currency.Mxn);
        var hi = new Money(2m, Currency.Mxn);

        (lo < hi).Should().BeTrue();
        (hi > lo).Should().BeTrue();
        (lo <= new Money(1m, Currency.Mxn)).Should().BeTrue();
        (hi >= new Money(2m, Currency.Mxn)).Should().BeTrue();
    }

    [Fact]
    public void CompareTo_Returns_1_For_Null_Other()
    {
        new Money(1m, Currency.Mxn).CompareTo(null).Should().Be(1);
    }

    [Fact]
    public void CompareTo_Throws_When_Currencies_Differ()
    {
        var a = new Money(1m, Currency.Mxn);
        var b = new Money(1m, Currency.Usd);
        var act = () => a.CompareTo(b);
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void Operators_Throw_On_Null()
    {
        Money? a = null;
        var b = new Money(1m, Currency.Mxn);
        Action add = () => _ = a! + b;
        Action sub = () => _ = a! - b;
        Action mul = () => _ = a! * 2m;
        Action gt  = () => _ = a! > b;
        Action lt  = () => _ = a! < b;
        Action ge  = () => _ = a! >= b;
        Action le  = () => _ = a! <= b;

        add.Should().Throw<ArgumentNullException>();
        sub.Should().Throw<ArgumentNullException>();
        mul.Should().Throw<ArgumentNullException>();
        gt.Should().Throw<ArgumentNullException>();
        lt.Should().Throw<ArgumentNullException>();
        ge.Should().Throw<ArgumentNullException>();
        le.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void Equality_Uses_Amount_And_Currency()
    {
        var a = new Money(1.23m, Currency.Mxn);
        var b = new Money(1.23m, Currency.Mxn);
        var c = new Money(1.23m, Currency.Usd);

        a.Should().Be(b);
        a.Should().NotBe(c);
        a.GetHashCode().Should().Be(b.GetHashCode());
    }

    [Fact]
    public void ToString_Formats_Amount_And_Currency()
    {
        new Money(1.2m, Currency.Mxn).ToString().Should().Be("1.20 MXN");
    }
}
