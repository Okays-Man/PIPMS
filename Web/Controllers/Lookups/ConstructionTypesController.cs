using Application.Features.Lookups.Commands.CreateConstructionType;
using Application.Features.Lookups.Commands.DeleteConstructionType;
using Application.Features.Lookups.Commands.UpdateConstructionType;
using Application.Features.Lookups.Queries.GetConstructionTypeById;
using Application.Features.Lookups.Queries.GetPaginatedConstructionTypes;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using Web.Controllers.Base;
using Web.ViewModels.Lookups.ConstructionType;

namespace Web.Controllers.Lookups
{
    [Authorize]
    public class ConstructionTypesController : BaseController
    {
        private readonly IMediator _mediator;

        public ConstructionTypesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 10, string? searchTerm = null)
        {
            var result = await _mediator.Send(new GetPaginatedConstructionTypesQuery(pageNumber, pageSize, searchTerm));
            return View(new ConstructionTypeIndexViewModel
            {
                SearchTerm = searchTerm,
                ConstructionTypes = result.Items.Select(x => new ConstructionTypeViewModel { Id = x.Id, Name = x.Name }).ToList(),
                Pagination = new ViewModels.Pagination.PaginationInfoViewModel { PageNumber = result.PageNumber, PageSize = result.PageSize, TotalCount = result.TotalCount }
            });
        }

        public IActionResult Create() => View(new ConstructionTypeFormViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ConstructionTypeFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            await _mediator.Send(new CreateConstructionTypeCommand(model.Name, CurrentUserId));
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var item = await _mediator.Send(new GetConstructionTypeByIdQuery(id));
            if (item == null) return NotFound();
            return View(new ConstructionTypeFormViewModel { Id = item.Id, Name = item.Name });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, ConstructionTypeFormViewModel model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            await _mediator.Send(new UpdateConstructionTypeCommand(id, model.Name, CurrentUserId));
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeleteConstructionTypeCommand(id));
            return RedirectToAction(nameof(Index));
        }
    }
}