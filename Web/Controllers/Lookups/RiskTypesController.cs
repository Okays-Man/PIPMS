using Application.Features.Lookups.Commands.CreateRiskType;
using Application.Features.Lookups.Commands.DeleteRiskType;
using Application.Features.Lookups.Commands.UpdateRiskType;
using Application.Features.Lookups.Queries.GetPaginatedRiskTypes;
using Application.Features.Lookups.Queries.GetRiskTypeById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using Web.Controllers.Base;
using Web.ViewModels.Lookups.RiskType;

namespace Web.Controllers.Lookups
{
    [Authorize]
    public class RiskTypesController : BaseController
    {
        private readonly IMediator _mediator;

        public RiskTypesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 10, string? searchTerm = null)
        {
            var result = await _mediator.Send(new GetPaginatedRiskTypesQuery(pageNumber, pageSize, searchTerm));
            return View(new RiskTypeIndexViewModel
            {
                SearchTerm = searchTerm,
                RiskTypes = result.Items.Select(x => new RiskTypeViewModel { Id = x.Id, Name = x.Name }).ToList(),
                Pagination = new ViewModels.Pagination.PaginationInfoViewModel { PageNumber = result.PageNumber, PageSize = result.PageSize, TotalCount = result.TotalCount }
            });
        }

        public IActionResult Create() => View(new RiskTypeFormViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RiskTypeFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            await _mediator.Send(new CreateRiskTypeCommand(model.Name, CurrentUserId));
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var item = await _mediator.Send(new GetRiskTypeByIdQuery(id));
            if (item == null) return NotFound();
            return View(new RiskTypeFormViewModel { Id = item.Id, Name = item.Name });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, RiskTypeFormViewModel model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            await _mediator.Send(new UpdateRiskTypeCommand(id, model.Name, CurrentUserId));
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeleteRiskTypeCommand(id));
            return RedirectToAction(nameof(Index));
        }
    }
}