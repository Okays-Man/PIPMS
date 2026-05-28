using Application.Common.Caching;
using Application.DTOs;
using Application.Features.Policies.Queries.GetLocationStatistics;
using Application.Features.Policies.Queries.GetPolicyLocations;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.Extensions.Options;
using Moq;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Web.Controllers;
using Web.Options;
using Web.ViewModels.Dashboard;
using Xunit;
using FluentAssertions;

namespace Tests.Web.Controllers
{
    public class HomeControllerTests
    {
        private readonly Mock<IMediator> _mediatorMock = new();
        private readonly Mock<ICacheService> _cacheServiceMock = new();
        private readonly IOptions<GoogleMapsOptions> _options = Options.Create(new GoogleMapsOptions { ApiKey = "fake-key" });
        private readonly HomeController _controller;

        public HomeControllerTests()
        {
            _controller = new HomeController(_mediatorMock.Object, _options, _cacheServiceMock.Object);
            _controller.TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>());

            var httpContext = new DefaultHttpContext();
            httpContext.Request.Headers["Referer"] = "http://localhost/Policies";
            _controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
        }

        [Fact]
        public async Task Index_ByProvince_ReturnsDashboardData()
        {
            var stats = new List<LocationStatisticDto> { new LocationStatisticDto("Bagmati", 10, 1000m) };
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetProvinceStatisticsQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(stats);

            var result = await _controller.Index("Province");

            var viewResult = Assert.IsType<ViewResult>(result);
            var model = Assert.IsType<DashboardIndexViewModel>(viewResult.Model);
            model.Statistics.Should().HaveCount(1);
            model.TotalPolicies.Should().Be(10);
            model.TopRegion.Should().Be("Bagmati");
        }

        [Fact]
        public async Task GetHeatmapData_ReturnsJsonResult()
        {
            var locations = new List<PolicyLocationDto> { new PolicyLocationDto(27.7, 85.3, 500m) };
            _mediatorMock.Setup(m => m.Send(It.IsAny<GetPolicyLocationsQuery>(), It.IsAny<CancellationToken>())).ReturnsAsync(locations);

            var result = await _controller.GetHeatmapData();

            var jsonResult = Assert.IsType<JsonResult>(result);
            var data = (IEnumerable<HeatmapPointViewModel>)jsonResult.Value!;
            data.Should().HaveCount(1);
            data.First().Latitude.Should().Be(27.7);
        }

        [Fact]
        public async Task ClearCache_ClearsCacheAndRedirects()
        {
            var urlHelperMock = new Mock<IUrlHelper>();
            urlHelperMock.Setup(u => u.IsLocalUrl(It.IsAny<string>())).Returns(true);
            _controller.Url = urlHelperMock.Object;

            var result = await _controller.ClearCache(CancellationToken.None);

            _cacheServiceMock.Verify(c => c.ClearAllAsync(It.IsAny<CancellationToken>()), Times.Once);
            var redirectResult = Assert.IsType<RedirectResult>(result);
            redirectResult.Url.Should().Be("http://localhost/Policies");
            _controller.TempData["SuccessMessage"].Should().Be("System cache cleared successfully.");
        }
    }
}