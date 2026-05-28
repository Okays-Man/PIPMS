using Application.Common.Caching;
using Application.Features.Policies.Queries.GetLocationStatistics;
using Application.Features.Policies.Queries.GetPolicyLocations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Web.Controllers.Base;
using Web.Options;
using Web.ViewModels;
using Web.ViewModels.Dashboard;

namespace Web.Controllers
{
    [Authorize]
    public class HomeController : BaseController
    {
        private readonly IMediator _mediator;
        private readonly GoogleMapsOptions _googleMapsOptions;
        private readonly ICacheService _cacheService;

        public HomeController(IMediator mediator, IOptions<GoogleMapsOptions> googleMapsOptions, ICacheService cacheService)
        {
            _mediator = mediator;
            _googleMapsOptions = googleMapsOptions.Value;
            _cacheService = cacheService;
        }

        public async Task<IActionResult> Index(string groupingType = "Province")
        {
            try
            {
                var viewModel = new DashboardIndexViewModel
                {
                    GroupingType = groupingType,
                    GoogleMapsApiKey = _googleMapsOptions.ApiKey
                };

                if (groupingType == "District")
                {
                    var districtStats = await _mediator.Send(new GetDistrictStatisticsQuery());
                    viewModel.Statistics = districtStats.Select(x => new LocationStatisticViewModel
                    {
                        GroupName = x.GroupName,
                        PolicyCount = x.PolicyCount,
                        TotalPremiumAmount = x.TotalPremiumAmount
                    }).ToList();
                }
                else
                {
                    var provinceStats = await _mediator.Send(new GetProvinceStatisticsQuery());
                    viewModel.Statistics = provinceStats.Select(x => new LocationStatisticViewModel
                    {
                        GroupName = x.GroupName,
                        PolicyCount = x.PolicyCount,
                        TotalPremiumAmount = x.TotalPremiumAmount
                    }).ToList();
                }

                return View(viewModel);
            }
            catch (System.Exception)
            {
                ShowError("Failed to load dashboard data.");
                return View(new DashboardIndexViewModel { GoogleMapsApiKey = _googleMapsOptions.ApiKey });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetHeatmapData()
        {
            var locations = await _mediator.Send(new GetPolicyLocationsQuery());
            return Json(locations.Select(l => new HeatmapPointViewModel
            {
                Latitude = l.Latitude,
                Longitude = l.Longitude,
                Weight = l.Weight
            }));
        }

        [AllowAnonymous]
        [Route("Home/Error/{statusCode?}")]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error(int? statusCode = null)
        {
            var feature = HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            var exception = feature?.Error;

            string message = "An unexpected error occurred.";
            int code = statusCode ?? 500;

            if (exception is Domain.Exceptions.DomainException dx)
            {
                message = dx.Message;
                code = 400;
            }
            else if (statusCode == 404)
            {
                message = "The requested resource could not be found.";
            }
            else if (statusCode == 429)
            {
                message = "Too many requests. Please slow down and try again later.";
            }
            else if (exception != null)
            {
                message = "An internal server error occurred while processing your request.";
            }
            else if (statusCode != null && statusCode != 500)
            {
                message = $"HTTP Error {statusCode}. Cannot fulfill this request.";
            }

            Response.StatusCode = code;

            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
                StatusCode = code,
                Message = message
            });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        [ValidateAntiForgeryToken]
        [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("ClearCacheLimiter")]
        public async Task<IActionResult> ClearCache(CancellationToken cancellationToken)
        {
            await _cacheService.ClearAllAsync(cancellationToken);
            ShowSuccess("System cache cleared successfully.");

            var referer = Request.Headers["Referer"].ToString();
            if (!string.IsNullOrEmpty(referer) && Url != null && Url.IsLocalUrl(referer))
            {
                return Redirect(referer);
            }

            return RedirectToAction("Index");
        }
    }
}