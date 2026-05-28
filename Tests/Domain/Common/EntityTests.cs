using System;
using System.Linq;
using Domain.Common;
using FluentAssertions;
using Xunit;

namespace Tests.Domain.Common
{
    public class EntityTests
    {
        private class TestEntity : Entity
        {
            public TestEntity() : base() { }
            
            public TestEntity(Guid id, Guid createdBy) : base(id, createdBy) { }

            public void ResetIdToDefault()
            {
                Id = Guid.Empty;
            }
        }

        private class TestDomainEvent : IDomainEvent
        {
            public string EventType => "TestDomainEvent";
            public DateTime OccurredOn { get; } = DateTime.UtcNow;
        }

        [Fact]
        public void Equals_WithSameInstance_ReturnsTrue()
        {
            var entity = new TestEntity(Guid.NewGuid(), Guid.NewGuid());

            var result = entity.Equals(entity);

            result.Should().BeTrue();
        }

        [Fact]
        public void Equals_WithSameId_ReturnsTrue()
        {
            var id = Guid.NewGuid();
            var entity1 = new TestEntity(id, Guid.NewGuid());
            var entity2 = new TestEntity(id, Guid.NewGuid());

            var result = entity1.Equals(entity2);

            result.Should().BeTrue();
        }

        [Fact]
        public void Equals_WithDifferentId_ReturnsFalse()
        {
            var entity1 = new TestEntity(Guid.NewGuid(), Guid.NewGuid());
            var entity2 = new TestEntity(Guid.NewGuid(), Guid.NewGuid());

            var result = entity1.Equals(entity2);

            result.Should().BeFalse();
        }

        [Fact]
        public void Equals_WithDefaultId_ReturnsFalse()
        {
            var entity1 = new TestEntity(); 
            var entity2 = new TestEntity(); 

            var result = entity1.Equals(entity2);

            result.Should().BeFalse();
        }

        [Fact]
        public void Equals_WithOneDefaultId_ReturnsFalse()
        {
            var entity1 = new TestEntity(Guid.NewGuid(), Guid.NewGuid());
            var entity2 = new TestEntity();

            var result1 = entity1.Equals(entity2);
            var result2 = entity2.Equals(entity1);

            result1.Should().BeFalse();
            result2.Should().BeFalse();
        }

        [Fact]
        public void Equals_WithNullOrDifferentType_ReturnsFalse()
        {
            var entity = new TestEntity(Guid.NewGuid(), Guid.NewGuid());
            object? nullObject = null;
            var differentTypeObject = new object();

            entity.Equals(nullObject).Should().BeFalse();
            entity.Equals(differentTypeObject).Should().BeFalse();
        }

        [Fact]
        public void GetHashCode_ReturnsIdHashCode()
        {
            var id = Guid.NewGuid();
            var entity = new TestEntity(id, Guid.NewGuid());

            var hashCode = entity.GetHashCode();

            hashCode.Should().Be(id.GetHashCode());
        }

        [Fact]
        public void DomainEvents_AddDomainEvent_AddsEventToList()
        {
            var entity = new TestEntity(Guid.NewGuid(), Guid.NewGuid());
            var domainEvent = new TestDomainEvent();

            entity.AddDomainEvent(domainEvent);

            entity.DomainEvents.Should().ContainSingle();
            entity.DomainEvents.First().Should().Be(domainEvent);
        }

        [Fact]
        public void DomainEvents_RemoveDomainEvent_RemovesEventFromList()
        {
            
            var entity = new TestEntity(Guid.NewGuid(), Guid.NewGuid());
            var domainEvent = new TestDomainEvent();
            entity.AddDomainEvent(domainEvent);

            
            entity.RemoveDomainEvent(domainEvent);

            
            entity.DomainEvents.Should().BeEmpty();
        }

        [Fact]
        public void DomainEvents_ClearDomainEvents_RemovesAllEvents()
        {
            
            var entity = new TestEntity(Guid.NewGuid(), Guid.NewGuid());
            entity.AddDomainEvent(new TestDomainEvent());
            entity.AddDomainEvent(new TestDomainEvent());
            
            // Verify initial state
            entity.DomainEvents.Should().HaveCount(2);

            
            entity.ClearDomainEvents();

            
            entity.DomainEvents.Should().BeEmpty();
        }
    }
}