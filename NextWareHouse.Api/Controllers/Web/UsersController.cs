using Application.Features.Commands.UserCommands;
using Application.Features.Queries.UserQueries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextWareHouse.Api.Controllers.Base;

namespace NextWareHouse.Api.Controllers.Web;

[Authorize]
public class UsersController : BaseApiController
{
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginUserCommand command)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        return Respond(await Mediator.Send(command));
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateUserCommand command)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        return Respond(await Mediator.Send(command));
    }

    [HttpPut("update")]
    public async Task<IActionResult> Update([FromBody] UpdateUserCommand command)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        return Respond(await Mediator.Send(command));
    }

    [HttpDelete("delete/{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
        => Respond(await Mediator.Send(new DeleteUserCommand { Id = id }));

    [HttpGet("get-by-id/{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
        => Respond(await Mediator.Send(new GetUserByIdQuery { Id = id }));

    [HttpGet("get-all")]
    public async Task<IActionResult> GetAll([FromQuery] bool? isActive = null)
        => Respond(await Mediator.Send(new GetAllUsersQuery { IsActive = isActive }));

    [HttpGet("get-all-with-pagination")]
    public async Task<IActionResult> GetAllWithPagination(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? searchQuery = null)
        => Respond(await Mediator.Send(new GetAllUsersWithPaginationQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            IsActive = isActive,
            SearchQuery = searchQuery
        }));
}
