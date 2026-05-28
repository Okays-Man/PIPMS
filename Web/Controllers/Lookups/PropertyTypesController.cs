using Application.Features.Lookups.Commands.CreatePropertyType;
using Application.Features.Lookups.Commands.DeletePropertyType;
using Application.Features.Lookups.Commands.UpdatePropertyType;
using Application.Features.Lookups.Queries.GetPaginatedPropertyTypes;
using Application.Features.Lookups.Queries.GetPropertyTypeById;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;
using Web.Controllers.Base;
using Web.ViewModels.Lookups.PropertyType;

namespace Web.Controllers.Lookups
{
    [Authorize]
    public class PropertyTypesController : BaseController
    {
        private readonly IMediator _mediator;

        public PropertyTypesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 10, string? searchTerm = null)
        {
            var result = await _mediator.Send(new GetPaginatedPropertyTypesQuery(pageNumber, pageSize, searchTerm));
            return View(new PropertyTypeIndexViewModel
            {
                SearchTerm = searchTerm,
                PropertyTypes = result.Items.Select(x => new PropertyTypeViewModel { Id = x.Id, Name = x.Name }).ToList(),
                Pagination = new ViewModels.Pagination.PaginationInfoViewModel { PageNumber = result.PageNumber, PageSize = result.PageSize, TotalCount = result.TotalCount }
            });
        }

        public IActionResult Create() => View(new PropertyTypeFormViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PropertyTypeFormViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            await _mediator.Send(new CreatePropertyTypeCommand(model.Name, CurrentUserId));
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(Guid id)
        {
            var item = await _mediator.Send(new GetPropertyTypeByIdQuery(id));
            if (item == null) return NotFound();
            return View(new PropertyTypeFormViewModel { Id = item.Id, Name = item.Name });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, PropertyTypeFormViewModel model)
        {
            if (id != model.Id) return BadRequest();
            if (!ModelState.IsValid) return View(model);
            await _mediator.Send(new UpdatePropertyTypeCommand(id, model.Name, CurrentUserId));
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _mediator.Send(new DeletePropertyTypeCommand(id));
            return RedirectToAction(nameof(Index));
        }
    }
}