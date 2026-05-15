using Pintacaritas.SharedKernel.Domain;

namespace Pintacaritas.SharedKernel.UnitTests.Domain;

public sealed class ValueObjectTests
{
    private sealed class Address : ValueObject
    {
        public string Street { get; }
        public string City { get; }
        public Address(string street, string city) { Street = street; City = city; }
        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Street;
            yield return City;
        }
    }

    private sealed class Coords : ValueObject
    {
        public double Lat { get; }
        public double Lng { get; }
        public Coords(double lat, double lng) { Lat = lat; Lng = lng; }
        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Lat;
            yield return Lng;
        }
    }

    [Fact]
    public void ValueObjects_With_Same_Components_Are_Equal()
    {
        var a = new Address("Reforma 1", "CDMX");
        var b = new Address("Reforma 1", "CDMX");

        a.Equals(b).Should().BeTrue();
        (a == b).Should().BeTrue();
        (a != b).Should().BeFalse();
        a.GetHashCode().Should().Be(b.GetHashCode());
    }

    [Fact]
    public void ValueObjects_With_Different_Components_Are_Not_Equal()
    {
        var a = new Address("Reforma 1", "CDMX");
        var b = new Address("Reforma 2", "CDMX");

        a.Equals(b).Should().BeFalse();
        (a == b).Should().BeFalse();
        (a != b).Should().BeTrue();
    }

    [Fact]
    public void ValueObjects_Of_Different_Types_Are_Not_Equal()
    {
        ValueObject a = new Address("a", "b");
        ValueObject b = new Coords(1, 2);

        a.Equals(b).Should().BeFalse();
    }

    [Fact]
    public void Equals_With_Null_Returns_False()
    {
        var a = new Address("x", "y");
        a.Equals((ValueObject?)null).Should().BeFalse();
        a.Equals((object?)null).Should().BeFalse();
        (a == null).Should().BeFalse();
        (null == a).Should().BeFalse();
    }

    [Fact]
    public void Equals_With_Self_Returns_True()
    {
        var a = new Address("x", "y");
        a.Equals(a).Should().BeTrue();
    }

    [Fact]
    public void Equals_Object_With_Non_ValueObject_Returns_False()
    {
        var a = new Address("x", "y");
        a.Equals(42).Should().BeFalse();
    }

    [Fact]
    public void Two_Null_ValueObjects_Are_Equal()
    {
        Address? a = null;
        Address? b = null;
        (a == b).Should().BeTrue();
        (a != b).Should().BeFalse();
    }
}
