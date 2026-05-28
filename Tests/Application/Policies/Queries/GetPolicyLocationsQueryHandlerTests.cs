using Application.Features.Policies.Queries.GetPolicyLocations;
using Domain.Entities;
using Domain.Repositories;
using Domain.ValueObjects;
using FluentAssertions;
using Moq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Tests.Application.Policies.Queries
{
    public class GetPolicyLocationsQueryHandlerTests
    {
        private readonly Mock<IPolicyRepository> _repoMock = new();
        private readonly GetPolicyLocationsQueryHandler _handler;

        public GetPolicyLocationsQueryHandlerTests()
        {
            _handler = new GetPolicyLocationsQueryHandler(_repoMock.Object);
        }

        [Fact]
        public async Task Handle_ReturnsAllPolicyLocations()
        {
            var query = new GetPolicyLocationsQuery();
            var policies = new List<Policy>
            {
                Policy.Create("POL-1", new InsuredPerson("A", new PhoneNumber("9800000000"), new EmailAddress("a@a.com"), "1"), new PropertyDetails(Guid.NewGuid(), "PT", Guid.NewGuid(), "CT", 2000, 1, 2026), new Address(Guid.NewGuid(), "P", Guid.NewGuid(), "D", Guid.NewGuid(), "M"), new Coordinates(27.5, 85.5), new Money(100), new Money(10), new RiskSnapshot(Guid.NewGuid(), "R"), new PolicyPeriod(new DateOnly(2000,1,1), new DateOnly(2001,1,1)), Guid.NewGuid(), DateTime.UtcNow),
                Policy.Create("POL-2", new InsuredPerson("B", new PhoneNumber("9800000000"), new EmailAddress("b@b.com"), "2"), new PropertyDetails(Guid.NewGuid(), "PT", Guid.NewGuid(), "CT", 2000, 1, 2026), new Address(Guid.NewGuid(), "P", Guid.NewGuid(), "D", Guid.NewGuid(), "M"), new Coordinates(27.6, 85.6), new Money(200), new Money(20), new RiskSnapshot(Guid.NewGuid(), "R"), new PolicyPeriod(new DateOnly(2000,1,1), new DateOnly(2001,1,1)), Guid.NewGuid(), DateTime.UtcNow)
            };

            _repoMock.Setup(r => r.GetAllLocationsAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(policies);

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Should().HaveCount(2);
            result.First().Latitude.Should().Be(27.5);
            result.First().Weight.Should().Be(10);
            result.Last().Latitude.Should().Be(27.6);
            result.Last().Weight.Should().Be(20);
        }
    }
}