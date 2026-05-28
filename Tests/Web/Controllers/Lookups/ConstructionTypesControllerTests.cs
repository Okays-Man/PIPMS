using Application.DTOs;
using Application.Features.Lookups.Commands.CreateConstructionType;
using Application.Features.Lookups.Commands.DeleteConstructionType;
using Application.Features.Lookups.Commands.UpdateConstructionType;
using Application.Features.Lookups.Queries.GetConstructionTypeById;
using Application.Features.Lookups.Queries.GetPaginatedConstructionTypes;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Web.Controllers.Lookups;
using Web.ViewModels.Lookups.ConstructionType;
using Xunit;
using FluentAssertions;

namespace Tests.Web.Controllers.Lookups
{
    public class ConstructionTypesControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock = new();
        private readonly ConstructionTypesController _controller;

        public ConstructionTypesControllerTests()
        {
            _controller = new ConstructionTypesController(_mediatorMock.Object);
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()) }, "mock"));
            _controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = user } };
        }

        [Fact]
        public async Task Index_ReturnsViewWithPaginatedData()
        {
            var paginatedResult = new PaginatedResult<LookupItemDto>(new[] { new LookupItemDto(Guid.NewGuid(), "RCC") }, 1, 1, 10);
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetPaginatedConstructionTypesQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(paginatedResult);

            var result = await _controller.Index(1, 10, null);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<ConstructionTypeIndexViewModel>(viewResult.Model);
            model.ConstructionTypes.Should().HaveCount(1);
        }

        [Fact]
        public async Task Create_Post_ValidModel_RedirectsToIndex()
        {
            var model = new ConstructionTypeFormViewModel { Name = "Steel Frame" };
            var result = await _controller.Create(model);

            Assert.IsType<RedirectToActionResult>(result);
            _mediatorMock.Verify(m => m.Send(It.Is<CreateConstructionTypeCommand>(c => c.Name == "Steel Frame"), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Edit_Post_ValidModel_RedirectsToIndex()
        {
            var id = Guid.NewGuid();
            var model = new ConstructionTypeFormViewModel { Id = id, Name = "Wood" };
            var result = await _controller.Edit(id, model);

            Assert.IsType<RedirectToActionResult>(result);
            _mediatorMock.Verify(m => m.Send(It.Is<UpdateConstructionTypeCommand>(c => c.Id == id && c.Name == "Wood"), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Delete_Post_RedirectsToIndex()
        {
            var id = Guid.NewGuid();
            var result = await _controller.Delete(id);

            Assert.IsType<RedirectToActionResult>(result);
            _mediatorMock.Verify(m => m.Send(It.Is<DeleteConstructionTypeCommand>(c => c.Id == id), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}