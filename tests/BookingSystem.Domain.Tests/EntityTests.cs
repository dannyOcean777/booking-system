using BookingSystem.Domain.Common;
using BookingSystem.Shared.Mediator;

namespace BookingSystem.Domain.Tests;

public class EntityTests
{
    private sealed record TestDomainEvent : INotification;

    private sealed class TestEntity : Entity
    {
        public void RaiseEvent(INotification domainEvent) => AddDomainEvent(domainEvent);
    }

    [Fact]
    public void NewEntity_HasUniqueNonEmptyId()
    {
        var first = new TestEntity();
        var second = new TestEntity();

        Assert.NotEqual(Guid.Empty, first.Id);
        Assert.NotEqual(first.Id, second.Id);
    }

    [Fact]
    public void NewEntity_HasNoDomainEvents()
    {
        var entity = new TestEntity();

        Assert.Empty(entity.DomainEvents);
    }

    [Fact]
    public void AddDomainEvent_AppendsToDomainEvents()
    {
        var entity = new TestEntity();
        var domainEvent = new TestDomainEvent();

        entity.RaiseEvent(domainEvent);

        Assert.Single(entity.DomainEvents);
        Assert.Same(domainEvent, entity.DomainEvents.Single());
    }

    [Fact]
    public void ClearDomainEvents_RemovesAllPendingEvents()
    {
        var entity = new TestEntity();
        entity.RaiseEvent(new TestDomainEvent());
        entity.RaiseEvent(new TestDomainEvent());

        entity.ClearDomainEvents();

        Assert.Empty(entity.DomainEvents);
    }
}
