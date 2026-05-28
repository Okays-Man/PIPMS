using Application.Features.Lookups.Commands.DeleteProvince;
using Domain.Entities.Lookups;
using Domain.Exceptions;
using Domain.Repositories;
using Domain.Services;

namespace Tests.Application.Lookups.Commands
{
    public class DeleteProvinceCommandHandlerTests
    {
        private readonly Mock<IProvinceRepository> _provinceRepoMock = new();
        private readonly Mock<IDistrictRepository> _districtRepoMock = new();
        private readonly Mock<IUnitOfWork> _uowMock = new();
        private readonly DeleteProvinceCommandHandler _handler;

        public DeleteProvinceCommandHandlerTests()
        {
            var domainService = new ProvinceDeletionDomainService(_districtRepoMock.Object);
            _handler = new DeleteProvinceCommandHandler(_provinceRepoMock.Object, domainService, _uowMock.Object);
        }

        [Fact]
        public async Task Handle_NotFound_ThrowsDomainException()
        {
            var command = new DeleteProvinceCommand(Guid.NewGuid());
            _provinceRepoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>())).ReturnsAsync((Province?)null);

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);
            await act.Should().ThrowAsync<DomainException>().WithMessage($"Province with ID {command.Id} not found.");
        }

        [Fact]
        public async Task Handle_WhenDomainServiceThrows_PassesExceptionUp()
        {
            var existing = new Province(Guid.NewGuid(), "Bagmati", Guid.NewGuid());
            var command = new DeleteProvinceCommand(existing.Id);
            _provinceRepoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>())).ReturnsAsync(existing);

            _districtRepoMock.Setup(r => r.GetAllAsync(existing.Id, null, It.IsAny<CancellationToken>())).ReturnsAsync(new[] { new District(Guid.NewGuid(), existing.Id, "Dist", Guid.NewGuid()) });

            Func<Task> act = async () => await _handler.Handle(command, CancellationToken.None);
            await act.Should().ThrowAsync<DomainException>().WithMessage("Cannot delete Province because it is currently referenced by one or more Districts.");
        }

        [Fact]
        public async Task Handle_ValidCommand_DeletesAndSaves()
        {
            var existing = new Province(Guid.NewGuid(), "Bagmati", Guid.NewGuid());
            var command = new DeleteProvinceCommand(existing.Id);
            _provinceRepoMock.Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>())).ReturnsAsync(existing);

            _districtRepoMock.Setup(r => r.GetAllAsync(existing.Id, null, It.IsAny<CancellationToken>())).ReturnsAsync(Array.Empty<District>());

            await _handler.Handle(command, CancellationToken.None);

            _provinceRepoMock.Verify(r => r.DeleteAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
            _uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}