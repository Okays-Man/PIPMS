using Application.DTOs;
using Application.Features.Policies.Queries.GetPolicyById;
using Domain.Entities;
using Domain.Repositories;
using Domain.ValueObjects;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;

namespace Tests.Application.Policies.Queries
{
    public class GetPolicyByIdQueryHandlerTests
    {
        private readonly Mock<IPolicyRepository> _repoMock = new();
        private readonly Mock<ILogger<GetPolicyByIdQueryHandler>> _loggerMock = new();
        private readonly GetPolicyByIdQueryHandler _handler;

        public GetPolicyByIdQueryHandlerTests()
        {
            _handler = new GetPolicyByIdQueryHandler(_repoMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_WhenPolicyNotFound_ReturnsNull()
        {
            var query = new GetPolicyByIdQuery(Guid.NewGuid());
            _repoMock.Setup(r => r.GetByIdAsync(query.Id, It.IsAny<CancellationToken>())).ReturnsAsync((Policy?)null);

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Should().BeNull();
        }

        [Fact]
        public async Task Handle_WhenPolicyFound_ReturnsMappedDto()
        {
            var policy = Policy.Create("POL-1", new InsuredPerson("John", new PhoneNumber("9800000000"), new EmailAddress("t@t.com"), "1"), new PropertyDetails(Guid.NewGuid(), "PT", Guid.NewGuid(), "CT", 2000, 1, 2026), new Address(Guid.NewGuid(), "P", Guid.NewGuid(), "D", Guid.NewGuid(), "M"), new Coordinates(0, 0), new Money(100), new Money(10), new RiskSnapshot(Guid.NewGuid(), "R"), new PolicyPeriod(new DateOnly(2000, 1, 1), new DateOnly(2001, 1, 1)), Guid.NewGuid(), DateTime.UtcNow);

            var query = new GetPolicyByIdQuery(policy.Id);
            _repoMock.Setup(r => r.GetByIdAsync(query.Id, It.IsAny<CancellationToken>())).ReturnsAsync(policy);

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Should().NotBeNull();
            result!.PolicyNumber.Should().Be("POL-1");
            result.InsuredName.Should().Be("John");
        }
    }
}