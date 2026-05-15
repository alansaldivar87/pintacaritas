using Pintacaritas.SharedKernel.Domain;

namespace Pintacaritas.SharedKernel.UnitTests.Domain;

public sealed class EntityTests
{
    private sealed class TestEntity : Entity<Guid>
    {
        public TestEntity(Guid id) : base(id) { }
    }

    private sealed class OtherEntity : Entity<Guid>
    {
        public OtherEntity(Guid id) : base(id) { }
    }

    [Fact]
    public void Entities_With_Same_Id_And_Type_Are_Equal()
    {
        var id = Guid.NewGuid();
        var a = new TestEntity(id);
        var b = new TestEntity(id);

        a.Equals(b).Should().BeTrue();
        (a == b).Should().BeTrue();
        (a != b).Should().BeFalse();
        a.GetHashCode().Should().Be(b.GetHashCode());
    }

    [Fact]
    public void Entities_With_Different_Ids_Are_Not_Equal()
    {
        var a = new TestEntity(Guid.NewGuid());
        var b = new TestEntity(Guid.NewGuid());

        a.Equals(b).Should().BeFalse();
        (a == b).Should().BeFalse();
        (a != b).Should().BeTrue();
    }

    [Fact]
    public void Entities_With_Different_Types_Are_Not_Equal_Even_With_Same_Id()
    {
        var id = Guid.NewGuid();
        Entity<Guid> a = new TestEntity(id);
        Entity<Guid> b = new OtherEntity(id);

        a.Equals(b).Should().BeFalse();
    }

    [Fact]
    public void Equals_With_Null_Returns_False()
    {
        var e = new TestEntity(Guid.NewGuid());

        e.Equals((Entity<Guid>?)null).Should().BeFalse();
        e.Equals((object?)null).Should().BeFalse();
        (e == null).Should().BeFalse();
        (null == e).Should().BeFalse();
    }

    [Fact]
    public void Equals_With_Self_Returns_True()
    {
        var e = new TestEntity(Guid.NewGuid());

        e.Equals(e).Should().BeTrue();
    }

    [Fact]
    public void Equals_Object_With_Non_Entity_Returns_False()
    {
        var e = new TestEntity(Guid.NewGuid());

        e.Equals("not an entity").Should().BeFalse();
    }

    [Fact]
    public void Two_Null_Entities_Are_Equal()
    {
        TestEntity? a = null;
        TestEntity? b = null;

        (a == b).Should().BeTrue();
        (a != b).Should().BeFalse();
    }

    [Fact]
    public void Constructor_Throws_On_Null_Id()
    {
        var act = () => new TestEntityRef(null!);
        act.Should().Throw<ArgumentNullException>();
    }

    private sealed class TestEntityRef : Entity<string>
    {
        public TestEntityRef(string id) : base(id) { }
    }
}
