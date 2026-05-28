using Application.Features.Lookups.Commands.CreateProvince;
using Application.Features.Lookups.Commands.DeleteProvince;
using Application.Features.Lookups.Commands.UpdateProvince;
using Application.Features.Lookups.Queries.GetPaginatedProvinces;
using Application.Features.Lookups.Queries.GetProvinceById;
using Domain.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using Web.Controllers.Base;
using Web.ViewModels.Lookups.Province;

namespace Web.Controllers.Lookups
{
    [Authorize]
    public class ProvincesController : BaseController
    {
        private readonly IMediator _mediator;
        public ProvincesController(IMediator mediator) => _mediator = mediator;

        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 10, string? searchTerm = null)
        {
            var result = await _mediator.Send(new GetPaginatedProvincesQuery(pageNumber, pageSize, searchTerm));
            return View(new ProvinceIndexViewModel
            {
                SearchTerm = searchTerm,
                Provinces = result.Items.Select(x => new ProvinceViewModel { Id = x.Id, Name = x.Name }).ToList(),
                Pagination = new ViewModels.Pagination.PaginationInfoViewModel { PageNumber = result.PageNumber, PageSize = result.PageSize, TotalCount = result.TotalCount }
            });
        }

        public IActionResult Create() => View(new ProvinceFormViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProvinceFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            try
            {
                await _mediator.Send(new CreateProvinceCommand(model.Name, CurrentUserId));
                ShowSuccess("Province created successfully.");
                return RedirectToAction(nameof(Index));
            }
            catch (DomainException ex)
            {
                ShowError(ex.Message);
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var item = await _mediator.Send(new GetProvinceByIdQuery(id));
            if (item == null) return NotFound();
            return View(new ProvinceFormViewModel { Id = item.Id, Name = item.Name });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, ProvinceFormViewModel model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            try
            {
                await _mediator.Send(new UpdateProvinceCommand(id, model.Name, CurrentUserId));
                ShowSuccess("Province updated successfully.");
                return RedirectToAction(nameof(Index));
            }
            catch (DomainException ex)
            {
                ShowError(ex.Message);
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _mediator.Send(new DeleteProvinceCommand(id));
                ShowSuccess("Province deleted successfully.");
            }
            catch (DomainException ex)
            {
                ShowError(ex.Message);
            }
            return RedirectToAction(nameof(Index));
        }
    }
}