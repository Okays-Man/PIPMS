using Application.Features.Lookups.Commands.CreateDistrict;
using Application.Features.Lookups.Commands.DeleteDistrict;
using Application.Features.Lookups.Commands.UpdateDistrict;
using Application.Features.Lookups.Queries.GetAllDistricts;
using Application.Features.Lookups.Queries.GetDistrictById;
using Application.Features.Lookups.Queries.GetPaginatedDistricts;
using Application.Features.Lookups.Queries.GetReferenceData;
using Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Linq;
using System.Threading.Tasks;
using Web.Controllers.Base;
using Web.ViewModels.Lookups.District;

namespace Web.Controllers.Lookups
{
    [Authorize]
    public class DistrictsController : BaseController
    {
        private readonly IMediator _mediator;
        public DistrictsController(IMediator mediator) => _mediator = mediator;

        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 10, string? searchTerm = null, Guid? provinceId = null)
        {
            var result = await _mediator.Send(new GetPaginatedDistrictsQuery(pageNumber, pageSize, searchTerm, provinceId));
            var referenceData = await _mediator.Send(new GetReferenceDataQuery());

            return View(new DistrictIndexViewModel
            {
                SearchTerm = searchTerm,
                ProvinceId = provinceId,
                Provinces = referenceData.Provinces.Select(p => new SelectListItem(p.Name, p.Id.ToString())),
                Districts = result.Items.Select(x => new DistrictViewModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    ProvinceId = x.ParentId,
                    ProvinceName = referenceData.Provinces.FirstOrDefault(p => p.Id == x.ParentId)?.Name ?? "Unknown"
                }).ToList(),
                Pagination = new ViewModels.Pagination.PaginationInfoViewModel { PageNumber = result.PageNumber, PageSize = result.PageSize, TotalCount = result.TotalCount }
            });
        }

        [HttpGet("Lookups/Districts/ByProvince/{provinceId}")]
        public async Task<IActionResult> GetByProvince(Guid provinceId)
        {
            var result = await _mediator.Send(new GetAllDistrictsQuery(provinceId, null));
            return Json(result);
        }

        public async Task<IActionResult> Create()
        {
            var viewModel = new DistrictFormViewModel();
            await PopulateProvincesAsync(viewModel);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DistrictFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateProvincesAsync(model);
                return View(model);
            }
            try
            {
                await _mediator.Send(new CreateDistrictCommand(model.ProvinceId, model.Name, CurrentUserId));
                ShowSuccess("District created successfully.");
                return RedirectToAction(nameof(Index));
            }
            catch (DomainException ex)
            {
                ShowError(ex.Message);
                ModelState.AddModelError(string.Empty, ex.Message);
                await PopulateProvincesAsync(model);
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var item = await _mediator.Send(new GetDistrictByIdQuery(id));
            if (item == null) return NotFound();

            var viewModel = new DistrictFormViewModel { Id = item.Id, Name = item.Name, ProvinceId = item.ParentId };
            await PopulateProvincesAsync(viewModel);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, DistrictFormViewModel model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid)
            {
                await PopulateProvincesAsync(model);
                return View(model);
            }
            try
            {
                await _mediator.Send(new UpdateDistrictCommand(id, model.ProvinceId, model.Name, CurrentUserId));
                ShowSuccess("District updated successfully.");
                return RedirectToAction(nameof(Index));
            }
            catch (DomainException ex)
            {
                ShowError(ex.Message);
                ModelState.AddModelError(string.Empty, ex.Message);
                await PopulateProvincesAsync(model);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _mediator.Send(new DeleteDistrictCommand(id));
                ShowSuccess("District deleted successfully.");
            }
            catch (DomainException ex)
            {
                ShowError(ex.Message);
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateProvincesAsync(DistrictFormViewModel model)
        {
            var data = await _mediator.Send(new GetReferenceDataQuery());
            model.Provinces = data.Provinces.Select(p => new SelectListItem(p.Name, p.Id.ToString()));
        }
    }
}