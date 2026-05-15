using Pintacaritas.SharedKernel.Domain;

namespace Pintacaritas.SharedKernel.UnitTests.Domain;

public sealed class AggregateRootTests
{
    private sealed record ThingHappened(Guid EventId, DateTimeOffset OccurredOn) : IDomainEvent;

    private sealed class TestRoot : AggregateRoot<Guid>
    {
        public TestRoot(Guid id) : base(id) { }
        public void DoSomething() => RaiseDomainEvent(new ThingHappened(Guid.NewGuid(), DateTimeOffset.UtcNow));
        public void RaiseNull() => RaiseDomainEvent(null!);
    }

    [Fact]
    public void New_Aggregate_Has_No_Domain_Events()
    {
        var r = new TestRoot(Guid.NewGuid());
        r.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void Raising_Event_Appends_To_DomainEvents()
    {
        var r = new TestRoot(Guid.NewGuid());

        r.DoSomething();
        r.DoSomething();

        r.DomainEvents.Should().HaveCount(2);
        r.DomainEvents.Should().AllBeOfType<ThingHappened>();
    }

    [Fact]
    public void ClearDomainEvents_Empties_The_List()
    {
        var r = new TestRoot(Guid.NewGuid());
        r.DoSomething();

        r.ClearDomainEvents();

        r.DomainEvents.Should().BeEmpty();
    }

    [Fact]
    public void Raising_Null_Throws()
    {
        var r = new TestRoot(Guid.NewGuid());
        var act = () => r.RaiseNull();
        act.Should().Throw<ArgumentNullException>();
    }
}
