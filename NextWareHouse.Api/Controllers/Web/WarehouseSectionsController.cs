using Application.Features.Commands.WarehouseSectionCommands;
using Application.Features.Queries.WarehouseSectionQueries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextWareHouse.Api.Controllers.Base;

namespace NextWareHouse.Api.Controllers.Web;

[Authorize]
public class WarehouseSectionsController : BaseApiController
{
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateWarehouseSectionCommand command)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        return Respond(await Mediator.Send(command));
    }

    [HttpPut("update")]
    public async Task<IActionResult> Update([FromBody] UpdateWarehouseSectionCommand command)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        return Respond(await Mediator.Send(command));
    }

    [HttpDelete("delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => Respond(await Mediator.Send(new DeleteWarehouseSectionCommand { Id = id }));

    [HttpGet("get-by-id/{id:int}")]
    public async Task<IActionResult> GetById(int id)
        => Respond(await Mediator.Send(new GetWarehouseSectionByIdQuery { Id = id }));

    [HttpGet("get-all")]
    public async Task<IActionResult> GetAll([FromQuery] bool? isActive = null)
        => Respond(await Mediator.Send(new GetAllWarehouseSectionsQuery { IsActive = isActive }));

    [HttpGet("get-all-with-pagination")]
    public async Task<IActionResult> GetAllWithPagination(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? searchQuery = null)
        => Respond(await Mediator.Send(new GetAllWarehouseSectionsWithPaginationQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            IsActive = isActive,
            SearchQuery = searchQuery
        }));
}
