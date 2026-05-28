using Application.DTOs;
using Application.Features.Lookups.Commands.CreateRiskType;
using Application.Features.Lookups.Commands.DeleteRiskType;
using Application.Features.Lookups.Commands.UpdateRiskType;
using Application.Features.Lookups.Queries.GetPaginatedRiskTypes;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Web.Controllers.Lookups;
using Web.ViewModels.Lookups.RiskType;
using Xunit;
using FluentAssertions;

namespace Tests.Web.Controllers.Lookups
{
    public class RiskTypesControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock = new();
        private readonly RiskTypesController _controller;

        public RiskTypesControllerTests()
        {
            _controller = new RiskTypesController(_mediatorMock.Object);
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()) }, "mock"));
            _controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = user } };
        }

        [Fact]
        public async Task Index_ReturnsViewWithData()
        {
            var paginatedResult = new PaginatedResult<LookupItemDto>(new[] { new LookupItemDto(Guid.NewGuid(), "High") }, 1, 1, 10);
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetPaginatedRiskTypesQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(paginatedResult);

            var result = await _controller.Index();
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.IsType<RiskTypeIndexViewModel>(viewResult.Model);
        }

        [Fact]
        public async Task Create_Post_ValidModel_RedirectsToIndex()
        {
            var model = new RiskTypeFormViewModel { Name = "Extreme" };
            var result = await _controller.Create(model);

            Assert.IsType<RedirectToActionResult>(result);
            _mediatorMock.Verify(m => m.Send(It.Is<CreateRiskTypeCommand>(c => c.Name == "Extreme"), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}