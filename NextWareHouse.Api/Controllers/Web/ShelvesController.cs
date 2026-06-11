using Application.Features.Commands.ShelfCommands;
using Application.Features.Queries.ShelfQueries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextWareHouse.Api.Controllers.Base;

namespace NextWareHouse.Api.Controllers.Web;

[Authorize]
public class ShelvesController : BaseApiController
{
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateShelfCommand command)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        return Respond(await Mediator.Send(command));
    }

    [HttpPut("update")]
    public async Task<IActionResult> Update([FromBody] UpdateShelfCommand command)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        return Respond(await Mediator.Send(command));
    }

    [HttpDelete("delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => Respond(await Mediator.Send(new DeleteShelfCommand { Id = id }));

    [HttpGet("get-by-id/{id:int}")]
    public async Task<IActionResult> GetById(int id)
        => Respond(await Mediator.Send(new GetShelfByIdQuery { Id = id }));

    [HttpGet("get-all")]
    public async Task<IActionResult> GetAll([FromQuery] bool? isActive = null)
        => Respond(await Mediator.Send(new GetAllShelvesQuery { IsActive = isActive }));

    [HttpGet("get-all-with-pagination")]
    public async Task<IActionResult> GetAllWithPagination(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? searchQuery = null)
        => Respond(await Mediator.Send(new GetAllShelvesWithPaginationQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            IsActive = isActive,
            SearchQuery = searchQuery
        }));
}
