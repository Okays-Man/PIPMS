using Application.Features.Lookups.Queries.GetReferenceData;
using Application.Features.Policies.Commands.CreatePolicy;
using Application.Features.Policies.Commands.DeletePolicy;
using Application.Features.Policies.Commands.UpdatePolicy;
using Application.Features.Policies.Queries.GetPaginatedPolicies;
using Application.Features.Policies.Queries.GetPolicyById;
using Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Options;
using System;
using System.Linq;
using System.Threading.Tasks;
using Web.Controllers.Base;
using Web.Options;
using Web.ViewModels.Policies;

namespace Web.Controllers
{
    [Authorize]
    public class PoliciesController : BaseController
    {
        private readonly IMediator _mediator;
        private readonly GoogleMapsOptions _googleMapsOptions;

        public PoliciesController(IMediator mediator, IOptions<GoogleMapsOptions> googleMapsOptions)
        {
            _mediator = mediator;
            _googleMapsOptions = googleMapsOptions.Value;
        }

        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 10, string? searchTerm = null, Guid? provinceId = null, Guid? districtId = null, Guid? riskTypeId = null, string? cursor = null)
        {
            var result = await _mediator.Send(new GetPaginatedPoliciesQuery(pageNumber, pageSize, searchTerm, provinceId, districtId, riskTypeId, cursor));
            var referenceData = await _mediator.Send(new GetReferenceDataQuery());

            return View(new PolicyIndexViewModel
            {
                SearchTerm = searchTerm,
                ProvinceId = provinceId,
                DistrictId = districtId,
                RiskTypeId = riskTypeId,
                Cursor = cursor,
                Policies = result.Items.Select(x => new PolicySummaryViewModel
                {
                    Id = x.Id,
                    PolicyNumber = x.PolicyNumber,
                    InsuredName = x.InsuredName,
                    ProvinceName = x.ProvinceName,
                    DistrictName = x.DistrictName,
                    SumInsuredAmount = x.SumInsuredAmount,
                    PremiumAmount = x.PremiumAmount,
                    RiskTypeName = x.RiskTypeName,
                    StartDate = x.StartDate,
                    EndDate = x.EndDate
                }).ToList(),
                Pagination = new ViewModels.Pagination.PaginationInfoViewModel 
                { 
                    PageNumber = result.PageNumber, 
                    PageSize = result.PageSize, 
                    TotalCount = result.TotalCount,
                    Cursor = cursor,
                    NextCursor = result.NextCursor
                },
                Provinces = referenceData.Provinces.Select(p => new SelectListItem(p.Name, p.Id.ToString())),
                Districts = referenceData.Districts.Select(d => new SelectListItem(d.Name, d.Id.ToString())),
                RiskTypes = referenceData.RiskTypes.Select(r => new SelectListItem(r.Name, r.Id.ToString()))
            });
        }

        public async Task<IActionResult> Details(Guid id)
        {
            var policy = await _mediator.Send(new GetPolicyByIdQuery(id));
            if (policy == null) return NotFound();

            var viewModel = new PolicyViewModel
            {
                Id = policy.Id,
                PolicyNumber = policy.PolicyNumber,
                InsuredName = policy.InsuredName,
                ContactNumber = policy.ContactNumber,
                EmailAddress = policy.EmailAddress,
                CitizenshipNumber = policy.CitizenshipNumber,
                PropertyTypeName = policy.PropertyTypeName,
                ConstructionTypeName = policy.ConstructionTypeName,
                YearBuilt = policy.YearBuilt,
                NumberOfFloors = policy.NumberOfFloors,
                ProvinceName = policy.ProvinceName,
                DistrictName = policy.DistrictName,
                MunicipalityName = policy.MunicipalityName,
                Latitude = policy.Latitude,
                Longitude = policy.Longitude,
                SumInsuredAmount = policy.SumInsuredAmount,
                PremiumAmount = policy.PremiumAmount,
                RiskTypeName = policy.RiskTypeName,
                StartDate = policy.StartDate,
                EndDate = policy.EndDate,
                GoogleMapsApiKey = _googleMapsOptions.ApiKey
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Create()
        {
            var viewModel = new PolicyFormViewModel { GoogleMapsApiKey = _googleMapsOptions.ApiKey };
            await PopulateReferenceDataAsync(viewModel);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PolicyFormViewModel model)
        {
            model.GoogleMapsApiKey = _googleMapsOptions.ApiKey;

            if (!ModelState.IsValid)
            {
                await PopulateReferenceDataAsync(model);
                return View(model);
            }

            try
            {
                await _mediator.Send(new CreatePolicyCommand(
                    model.PolicyNumber, model.InsuredName, model.ContactNumber, model.EmailAddress, model.CitizenshipNumber,
                    model.PropertyTypeId, model.ConstructionTypeId, model.YearBuilt, model.NumberOfFloors,
                    model.ProvinceId, model.DistrictId, model.MunicipalityId, model.Latitude, model.Longitude,
                    model.SumInsuredAmount, model.PremiumAmount, model.RiskTypeId, model.StartDate, model.EndDate, CurrentUserId));

                ShowSuccess("Policy created successfully.");
                return RedirectToAction(nameof(Index));
            }
            catch (DomainException ex)
            {
                ShowError(ex.Message);
                ModelState.AddModelError(string.Empty, ex.Message);
                await PopulateReferenceDataAsync(model);
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var policy = await _mediator.Send(new GetPolicyByIdQuery(id));
            if (policy == null) return NotFound();

            var viewModel = new PolicyFormViewModel
            {
                Id = policy.Id,
                PolicyNumber = policy.PolicyNumber,
                InsuredName = policy.InsuredName,
                ContactNumber = policy.ContactNumber,
                EmailAddress = policy.EmailAddress,
                CitizenshipNumber = policy.CitizenshipNumber,
                PropertyTypeId = policy.PropertyTypeId,
                ConstructionTypeId = policy.ConstructionTypeId,
                YearBuilt = policy.YearBuilt,
                NumberOfFloors = policy.NumberOfFloors,
                ProvinceId = policy.ProvinceId,
                DistrictId = policy.DistrictId,
                MunicipalityId = policy.MunicipalityId,
                Latitude = policy.Latitude,
                Longitude = policy.Longitude,
                SumInsuredAmount = policy.SumInsuredAmount,
                PremiumAmount = policy.PremiumAmount,
                RiskTypeId = policy.RiskTypeId,
                StartDate = policy.StartDate,
                EndDate = policy.EndDate,
                GoogleMapsApiKey = _googleMapsOptions.ApiKey
            };
            await PopulateReferenceDataAsync(viewModel);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, PolicyFormViewModel model)
        {
            model.GoogleMapsApiKey = _googleMapsOptions.ApiKey;

            if (id != model.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                await PopulateReferenceDataAsync(model);
                return View(model);
            }

            try
            {
                await _mediator.Send(new UpdatePolicyCommand(
                    model.Id!.Value, model.InsuredName, model.ContactNumber, model.EmailAddress, model.CitizenshipNumber,
                    model.PropertyTypeId, model.ConstructionTypeId, model.YearBuilt, model.NumberOfFloors,
                    model.ProvinceId, model.DistrictId, model.MunicipalityId, model.Latitude, model.Longitude,
                    model.SumInsuredAmount, model.PremiumAmount, model.RiskTypeId, model.StartDate, model.EndDate, CurrentUserId));

                ShowSuccess("Policy updated successfully.");
                return RedirectToAction(nameof(Index));
            }
            catch (DomainException ex)
            {
                ShowError(ex.Message);
                ModelState.AddModelError(string.Empty, ex.Message);
                await PopulateReferenceDataAsync(model);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _mediator.Send(new DeletePolicyCommand(id));
                ShowSuccess("Policy deleted successfully.");
            }
            catch (DomainException ex)
            {
                ShowError(ex.Message);
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateReferenceDataAsync(PolicyFormViewModel model)
        {
            var data = await _mediator.Send(new GetReferenceDataQuery());
            model.Provinces = data.Provinces.Select(p => new SelectListItem(p.Name, p.Id.ToString()));
            model.PropertyTypes = data.PropertyTypes.Select(pt => new SelectListItem(pt.Name, pt.Id.ToString()));
            model.ConstructionTypes = data.ConstructionTypes.Select(ct => new SelectListItem(ct.Name, ct.Id.ToString()));
            model.RiskTypes = data.RiskTypes.Select(rt => new SelectListItem(rt.Name, rt.Id.ToString()));
        }
    }
}