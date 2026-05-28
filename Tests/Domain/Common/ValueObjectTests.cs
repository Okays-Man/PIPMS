using System.Collections.Generic;
using Domain.Common;
using FluentAssertions;
using Xunit;

namespace Tests.Domain.Common
{
    public class ValueObjectTests
    {
        private class AddressValueObject : ValueObject
        {
            public string Street { get; }
            public string City { get; }
            public string? ZipCode { get; } 

            public AddressValueObject(string street, string city, string? zipCode = null)
            {
                Street = street;
                City = city;
                ZipCode = zipCode;
            }

            protected override IEnumerable<object?> GetEqualityComponents()
            {
                yield return Street;
                yield return City;
                yield return ZipCode;
            }
        }

        private class LocationValueObject : ValueObject
        {
            public string Street { get; }
            public string City { get; }
            public string? ZipCode { get; }

            public LocationValueObject(string street, string city, string? zipCode = null)
            {
                Street = street;
                City = city;
                ZipCode = zipCode;
            }

            protected override IEnumerable<object?> GetEqualityComponents()
            {
                yield return Street;
                yield return City;
                yield return ZipCode;
            }
        }

        [Fact]
        public void Equals_WithSameComponents_ReturnsTrue()
        {
            
            var address1 = new AddressValueObject("123 Main St", "Kathmandu", "44600");
            var address2 = new AddressValueObject("123 Main St", "Kathmandu", "44600");

            
            var result = address1.Equals(address2);

            
            result.Should().BeTrue();
        }

        [Fact]
        public void Equals_WithDifferentComponents_ReturnsFalse()
        {
            
            var address1 = new AddressValueObject("123 Main St", "Kathmandu", "44600");
            var address2 = new AddressValueObject("456 Broad St", "Lalitpur", "44700");
            var address3 = new AddressValueObject("123 Main St", "Kathmandu", "99999"); 

            address1.Equals(address2).Should().BeFalse();
            address1.Equals(address3).Should().BeFalse();
        }

        [Fact]
        public void Equals_WithDifferentTypesButSameComponents_ReturnsFalse()
        {
            
            var address = new AddressValueObject("123 Main St", "Kathmandu", "44600");
            var location = new LocationValueObject("123 Main St", "Kathmandu", "44600");

            
            var result = address.Equals(location);

            
            result.Should().BeFalse();
        }

        [Fact]
        public void Equals_WithNullObject_ReturnsFalse()
        {
            
            var address = new AddressValueObject("123 Main St", "Kathmandu", "44600");

            
            var result = address.Equals(null);

            
            result.Should().BeFalse();
        }

        [Fact]
        public void GetHashCode_WithSameComponents_ReturnsSameHashCode()
        {
            
            var address1 = new AddressValueObject("123 Main St", "Kathmandu", "44600");
            var address2 = new AddressValueObject("123 Main St", "Kathmandu", "44600");

            
            var hash1 = address1.GetHashCode();
            var hash2 = address2.GetHashCode();

            
            hash1.Should().Be(hash2);
        }

        [Fact]
        public void GetHashCode_WithDifferentComponents_ReturnsDifferentHashCodes()
        {
            
            var address1 = new AddressValueObject("123 Main St", "Kathmandu", "44600");
            var address2 = new AddressValueObject("456 Broad St", "Lalitpur", "44700");

            
            var hash1 = address1.GetHashCode();
            var hash2 = address2.GetHashCode();

            
            hash1.Should().NotBe(hash2);
        }

        [Fact]
        public void GetHashCode_WithNullComponents_HandlesGracefullyAndReturnsConsistentHash()
        {
            
            var address1 = new AddressValueObject("123 Main St", "Kathmandu", null);
            var address2 = new AddressValueObject("123 Main St", "Kathmandu", null);

            
            var hash1 = address1.GetHashCode();
            var hash2 = address2.GetHashCode();

            
            hash1.Should().Be(hash2);
        }
    }
}