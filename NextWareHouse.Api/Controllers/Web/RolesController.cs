using Application.Features.Commands.RoleCommands;
using Application.Features.Queries.RoleQueries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextWareHouse.Api.Controllers.Base;

namespace NextWareHouse.Api.Controllers.Web;

[Authorize]
public class RolesController : BaseApiController
{
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateRoleCommand command)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        return Respond(await Mediator.Send(command));
    }

    [HttpPut("update")]
    public async Task<IActionResult> Update([FromBody] UpdateRoleCommand command)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        return Respond(await Mediator.Send(command));
    }

    [HttpDelete("delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => Respond(await Mediator.Send(new DeleteRoleCommand { Id = id }));

    [HttpGet("get-by-id/{id:int}")]
    public async Task<IActionResult> GetById(int id)
        => Respond(await Mediator.Send(new GetRoleByIdQuery { Id = id }));

    [HttpGet("get-all")]
    public async Task<IActionResult> GetAll([FromQuery] bool? isActive = null)
        => Respond(await Mediator.Send(new GetAllRolesQuery { IsActive = isActive }));

    [HttpGet("get-all-with-pagination")]
    public async Task<IActionResult> GetAllWithPagination(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? searchQuery = null)
        => Respond(await Mediator.Send(new GetAllRolesWithPaginationQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            IsActive = isActive,
            SearchQuery = searchQuery
        }));
}
