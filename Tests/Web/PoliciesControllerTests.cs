using Application.Features.Lookups.Queries.GetReferenceData;
using Application.Features.Policies.Commands.CreatePolicy;
using Application.DTOs;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.Options;
using Web.Controllers;
using Web.Options;
using Web.ViewModels.Policies;
using Domain.Exceptions;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace Tests.Web
{
    public class PoliciesControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock = new();
        private readonly PoliciesController _controller;

        public PoliciesControllerTests()
        {
            var optionsMock = Options.Create(new GoogleMapsOptions { ApiKey = "fake-key" });
            _controller = new PoliciesController(_mediatorMock.Object, optionsMock);

            var tempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>());
            _controller.TempData = tempData;

            // Setup User for BaseController.CurrentUserId
            var user = new ClaimsPrincipal(new ClaimsIdentity(new Claim[] {
                new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString())
            }, "mock"));
            _controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext { User = user } };
        }

        [Fact]
        public async Task Create_Post_ValidModel_RedirectsToIndex_AndSendsCommand()
        {
            var viewModel = new PolicyFormViewModel
            {
                PolicyNumber = "POL-01",
                InsuredName = "Test Insured",
                ContactNumber = "9840",
                EmailAddress = "test@test.com",
                CitizenshipNumber = "123",
                Latitude = 27,
                Longitude = 85,
                SumInsuredAmount = 1000m,
                PremiumAmount = 10m
            };

            var result = await _controller.Create(viewModel);

            var redirectToActionResult = Assert.IsType<RedirectToActionResult>(result);
            redirectToActionResult.ActionName.Should().Be("Index");

            _mediatorMock.Verify(m => m.Send(It.Is<CreatePolicyCommand>(c => c.PolicyNumber == "POL-01"), It.IsAny<CancellationToken>()), Times.Once);
            _controller.TempData["SuccessMessage"].Should().NotBeNull();
        }

        [Fact]
        public async Task Create_Post_DomainException_ReturnsViewWithError()
        {
            var viewModel = new PolicyFormViewModel();
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetReferenceDataQuery>(), It.IsAny<CancellationToken>()))
                         .ReturnsAsync(new ReferenceDataDto(new List<LookupItemDto>(), new List<LocationLookupItemDto>(), new List<LocationLookupItemDto>(), new List<LookupItemDto>(), new List<LookupItemDto>(), new List<LookupItemDto>()));

            _mediatorMock.Setup(m => m.Send(It.IsAny<CreatePolicyCommand>(), It.IsAny<CancellationToken>()))
                         .ThrowsAsync(new DomainException("Duplicate policy number"));

            var result = await _controller.Create(viewModel);

            var viewResult = Assert.IsType<ViewResult>(result);
            viewResult.Model.Should().BeEquivalentTo(viewModel);
            _controller.ModelState.ErrorCount.Should().BeGreaterThan(0);
            _controller.TempData["ErrorMessage"].Should().Be("Duplicate policy number");
        }
    }
}