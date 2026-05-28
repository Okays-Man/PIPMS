using Application.DTOs;
using Application.Features.Lookups.Commands.CreatePropertyType;
using Application.Features.Lookups.Commands.DeletePropertyType;
using Application.Features.Lookups.Commands.UpdatePropertyType;
using Application.Features.Lookups.Queries.GetPaginatedPropertyTypes;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Web.Controllers.Lookups;
using Web.ViewModels.Lookups.PropertyType;
using Xunit;
using FluentAssertions;

namespace Tests.Web.Controllers.Lookups
{
    public class PropertyTypesControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock = new();
        private readonly PropertyTypesController _controller;

        public PropertyTypesControllerTests()
        {
            _controller = new PropertyTypesController(_mediatorMock.Object);
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()) }, "mock"));
            _controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = user } };
        }

        [Fact]
        public async Task Index_ReturnsViewWithData()
        {
            var paginatedResult = new PaginatedResult<LookupItemDto>(new[] { new LookupItemDto(Guid.NewGuid(), "Commercial") }, 1, 1, 10);
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetPaginatedPropertyTypesQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(paginatedResult);

            var result = await _controller.Index();
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.IsType<PropertyTypeIndexViewModel>(viewResult.Model);
        }

        [Fact]
        public async Task Create_Post_ValidModel_RedirectsToIndex()
        {
            var model = new PropertyTypeFormViewModel { Name = "Commercial" };
            var result = await _controller.Create(model);

            Assert.IsType<RedirectToActionResult>(result);
            _mediatorMock.Verify(m => m.Send(It.Is<CreatePropertyTypeCommand>(c => c.Name == "Commercial"), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}