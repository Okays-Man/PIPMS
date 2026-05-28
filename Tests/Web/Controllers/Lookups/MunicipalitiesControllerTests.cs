using Application.DTOs;
using Application.Features.Lookups.Commands.CreateMunicipality;
using Application.Features.Lookups.Commands.DeleteMunicipality;
using Application.Features.Lookups.Commands.UpdateMunicipality;
using Application.Features.Lookups.Queries.GetPaginatedMunicipalities;
using Application.Features.Lookups.Queries.GetReferenceData;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;
using Web.Controllers.Lookups;
using Web.ViewModels.Lookups.Municipality;
using Xunit;
using FluentAssertions;
using System.Collections.Generic;

namespace Tests.Web.Controllers.Lookups
{
    public class MunicipalitiesControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock = new();
        private readonly MunicipalitiesController _controller;

        public MunicipalitiesControllerTests()
        {
            _controller = new MunicipalitiesController(_mediatorMock.Object);
            _controller.TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>());
            var user = new ClaimsPrincipal(new ClaimsIdentity(new[] { new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString()) }, "mock"));
            _controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = user } };
        }

        [Fact]
        public async Task Index_ReturnsViewWithData()
        {
            var paginatedResult = new PaginatedResult<LocationLookupItemDto>(new[] { new LocationLookupItemDto(Guid.NewGuid(), Guid.NewGuid(), "KTM Metro") }, 1, 1, 10);
            var refData = new ReferenceDataDto(new List<LookupItemDto>(), new List<LocationLookupItemDto>(), new List<LocationLookupItemDto>(), new List<LookupItemDto>(), new List<LookupItemDto>(), new List<LookupItemDto>());

            _mediatorMock.Setup(m => m.Send(It.IsAny<GetPaginatedMunicipalitiesQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(paginatedResult);
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetReferenceDataQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(refData);

            var result = await _controller.Index();
            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<MunicipalityIndexViewModel>(viewResult.Model);
            model.Municipalities.Should().HaveCount(1);
        }

        [Fact]
        public async Task Create_Post_ValidModel_RedirectsToIndex()
        {
            var model = new MunicipalityFormViewModel { Name = "New Metro", DistrictId = Guid.NewGuid() };
            var result = await _controller.Create(model);

            Assert.IsType<RedirectToActionResult>(result);
            _mediatorMock.Verify(m => m.Send(It.Is<CreateMunicipalityCommand>(c => c.Name == "New Metro"), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}