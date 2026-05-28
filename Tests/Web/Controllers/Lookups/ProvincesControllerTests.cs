using Application.DTOs;
using Application.Features.Lookups.Commands.CreateProvince;
using Application.Features.Lookups.Commands.DeleteProvince;
using Application.Features.Lookups.Commands.UpdateProvince;
using Application.Features.Lookups.Queries.GetPaginatedProvinces;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using System;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Web.Controllers.Lookups;
using Web.ViewModels.Lookups.Province;
using Xunit;
using FluentAssertions;

namespace Tests.Web.Controllers.Lookups
{
    public class ProvincesControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock = new();
        private readonly ProvincesController _controller;

        public ProvincesControllerTests()
        {
            _controller = new ProvincesController(_mediatorMock.Object);
            _controller.TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>());
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()) }, "mock"));
            _controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = user } };
        }

        [Fact]
        public async Task Index_ReturnsViewWithData()
        {
            var paginatedResult = new PaginatedResult<LookupItemDto>(new[] { new LookupItemDto(Guid.NewGuid(), "Bagmati") }, 1, 1, 10);
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetPaginatedProvincesQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(paginatedResult);

            var result = await _controller.Index();
            var viewResult = Assert.IsType<ViewResult>(result);
            Assert.IsType<ProvinceIndexViewModel>(viewResult.Model);
        }

        [Fact]
        public async Task Delete_Post_RedirectsToIndex()
        {
            var result = await _controller.Delete(Guid.NewGuid());

            Assert.IsType<RedirectToActionResult>(result);
            _mediatorMock.Verify(m => m.Send(It.IsAny<DeleteProvinceCommand>(), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}