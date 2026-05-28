using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Application.DTOs;
using Application.Features.Lookups.Commands.CreateDistrict;
using Application.Features.Lookups.Queries.GetReferenceData;
using Application.Features.Lookups.Queries.GetPaginatedDistricts;
using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using Web.Controllers.Lookups;
using Web.ViewModels.Lookups.District;
using Xunit;

namespace Tests.Web.Controllers.Lookups
{
    public class DistrictsControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock = new();
        private readonly DistrictsController _controller;

        public DistrictsControllerTests()
        {
            _controller = new DistrictsController(_mediatorMock.Object);

            var tempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>());
            _controller.TempData = tempData;

            var user = new ClaimsPrincipal(new ClaimsIdentity(new[] {
                new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString())
            }, "mock"));
            _controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = user } };
        }

        [Fact]
        public async Task Index_ReturnsViewWithFilteredDistrictsAndReferenceData()
        {
            var referenceData = new ReferenceDataDto(
                Provinces: new[] { new LookupItemDto(Guid.NewGuid(), "Bagmati") },
                Districts: Array.Empty<LocationLookupItemDto>(),
                Municipalities: Array.Empty<LocationLookupItemDto>(),
                PropertyTypes: Array.Empty<LookupItemDto>(),
                ConstructionTypes: Array.Empty<LookupItemDto>(),
                RiskTypes: Array.Empty<LookupItemDto>());

            var paginatedResult = new PaginatedResult<LocationLookupItemDto>(
                Items: new[] { new LocationLookupItemDto(Guid.NewGuid(), referenceData.Provinces.First().Id, "Kathmandu") },
                TotalCount: 1,
                PageNumber: 1,
                PageSize: 10);

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetPaginatedDistrictsQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(paginatedResult);
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetReferenceDataQuery>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(referenceData);

            var result = await _controller.Index(1, 10, "KTM", referenceData.Provinces.First().Id);

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<DistrictIndexViewModel>(viewResult.Model);
            model.Districts.Should().HaveCount(1);
            model.Districts.First().Name.Should().Be("Kathmandu");
            model.Districts.First().ProvinceName.Should().Be("Bagmati");
        }

        [Fact]
        public async Task Create_Post_ValidModel_RedirectsToIndex()
        {
            var viewModel = new DistrictFormViewModel { Name = "Jhapa", ProvinceId = Guid.NewGuid() };

            var result = await _controller.Create(viewModel);

            var redirectResult = Assert.IsType<RedirectToActionResult>(result);
            redirectResult.ActionName.Should().Be("Index");
            _mediatorMock.Verify(m => m.Send(It.Is<CreateDistrictCommand>(c => c.Name == "Jhapa" && c.ProvinceId == viewModel.ProvinceId), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}