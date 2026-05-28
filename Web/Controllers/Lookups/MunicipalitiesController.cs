using Application.Features.Lookups.Commands.CreateMunicipality;
using Application.Features.Lookups.Commands.DeleteMunicipality;
using Application.Features.Lookups.Commands.UpdateMunicipality;
using Application.Features.Lookups.Queries.GetAllMunicipalities;
using Application.Features.Lookups.Queries.GetMunicipalityById;
using Application.Features.Lookups.Queries.GetPaginatedMunicipalities;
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
using Web.ViewModels.Lookups.Municipality;

namespace Web.Controllers.Lookups
{
    [Authorize]
    public class MunicipalitiesController : BaseController
    {
        private readonly IMediator _mediator;
        public MunicipalitiesController(IMediator mediator) => _mediator = mediator;

        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 10, string? searchTerm = null, Guid? districtId = null)
        {
            var result = await _mediator.Send(new GetPaginatedMunicipalitiesQuery(pageNumber, pageSize, searchTerm, districtId));
            var referenceData = await _mediator.Send(new GetReferenceDataQuery());

            return View(new MunicipalityIndexViewModel
            {
                SearchTerm = searchTerm,
                DistrictId = districtId,
                Districts = referenceData.Districts.Select(d => new SelectListItem(d.Name, d.Id.ToString())),
                Municipalities = result.Items.Select(x => new MunicipalityViewModel
                {
                    Id = x.Id,
                    Name = x.Name,
                    DistrictId = x.ParentId,
                    DistrictName = referenceData.Districts.FirstOrDefault(d => d.Id == x.ParentId)?.Name ?? "Unknown"
                }).ToList(),
                Pagination = new ViewModels.Pagination.PaginationInfoViewModel { PageNumber = result.PageNumber, PageSize = result.PageSize, TotalCount = result.TotalCount }
            });
        }

        [HttpGet("Lookups/Municipalities/ByDistrict/{districtId}")]
        public async Task<IActionResult> GetByDistrict(Guid districtId)
        {
            var result = await _mediator.Send(new GetAllMunicipalitiesQuery(districtId, null));
            return Json(result);
        }

        public async Task<IActionResult> Create()
        {
            var viewModel = new MunicipalityFormViewModel();
            await PopulateDistrictsAsync(viewModel);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MunicipalityFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDistrictsAsync(model);
                return View(model);
            }
            try
            {
                await _mediator.Send(new CreateMunicipalityCommand(model.DistrictId, model.Name, CurrentUserId));
                ShowSuccess("Municipality created successfully.");
                return RedirectToAction(nameof(Index));
            }
            catch (DomainException ex)
            {
                ShowError(ex.Message);
                ModelState.AddModelError(string.Empty, ex.Message);
                await PopulateDistrictsAsync(model);
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var item = await _mediator.Send(new GetMunicipalityByIdQuery(id));
            if (item == null) return NotFound();

            var viewModel = new MunicipalityFormViewModel { Id = item.Id, Name = item.Name, DistrictId = item.ParentId };
            await PopulateDistrictsAsync(viewModel);
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, MunicipalityFormViewModel model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid)
            {
                await PopulateDistrictsAsync(model);
                return View(model);
            }
            try
            {
                await _mediator.Send(new UpdateMunicipalityCommand(id, model.DistrictId, model.Name, CurrentUserId));
                ShowSuccess("Municipality updated successfully.");
                return RedirectToAction(nameof(Index));
            }
            catch (DomainException ex)
            {
                ShowError(ex.Message);
                ModelState.AddModelError(string.Empty, ex.Message);
                await PopulateDistrictsAsync(model);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _mediator.Send(new DeleteMunicipalityCommand(id));
                ShowSuccess("Municipality deleted successfully.");
            }
            catch (DomainException ex)
            {
                ShowError(ex.Message);
            }
            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateDistrictsAsync(MunicipalityFormViewModel model)
        {
            var data = await _mediator.Send(new GetReferenceDataQuery());
            model.Districts = data.Districts.Select(d => new SelectListItem(d.Name, d.Id.ToString()));
        }
    }
}