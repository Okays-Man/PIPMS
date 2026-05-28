using Application.DTOs;
using Application.Features.Policies.Queries.GetPolicyByNumber;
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
    public class GetPolicyByNumberQueryHandlerTests
    {
        private readonly Mock<IPolicyRepository> _repoMock = new();
        private readonly Mock<ILogger<GetPolicyByNumberQueryHandler>> _loggerMock = new();
        private readonly GetPolicyByNumberQueryHandler _handler;

        public GetPolicyByNumberQueryHandlerTests()
        {
            _handler = new GetPolicyByNumberQueryHandler(_repoMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Handle_WhenPolicyNotFound_ReturnsNull()
        {
            var query = new GetPolicyByNumberQuery("NON-EXISTENT");
            _repoMock.Setup(r => r.GetByPolicyNumberAsync(query.PolicyNumber, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Policy?)null);

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Should().BeNull();
        }

        [Fact]
        public async Task Handle_WhenPolicyFound_ReturnsMappedDto()
        {
            var policy = Policy.Create("POL-TEST-09",
                new InsuredPerson("Ram Bahadur", new PhoneNumber("9841000000"), new EmailAddress("ram@test.com"), "123-456"),
                new PropertyDetails(Guid.NewGuid(), "PT", Guid.NewGuid(), "CT", 2018, 3, 2026),
                new Address(Guid.NewGuid(), "P", Guid.NewGuid(), "D", Guid.NewGuid(), "M"),
                new Coordinates(27.7, 85.3), new Money(12000000), new Money(25000),
                new RiskSnapshot(Guid.NewGuid(), "M"),
                new PolicyPeriod(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1)),
                Guid.NewGuid(), DateTime.UtcNow);

            var query = new GetPolicyByNumberQuery("POL-TEST-09");
            _repoMock.Setup(r => r.GetByPolicyNumberAsync(query.PolicyNumber, It.IsAny<CancellationToken>()))
                .ReturnsAsync(policy);

            var result = await _handler.Handle(query, CancellationToken.None);

            result.Should().NotBeNull();
            result!.PolicyNumber.Should().Be("POL-TEST-09");
            result.InsuredName.Should().Be("Ram Bahadur");
        }
    }
}