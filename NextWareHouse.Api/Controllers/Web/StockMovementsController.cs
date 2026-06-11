using Application.Features.Commands.StockMovementCommands;
using Application.Features.Queries.StockMovementQueries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextWareHouse.Api.Controllers.Base;

namespace NextWareHouse.Api.Controllers.Web;

[Authorize]
public class StockMovementsController : BaseApiController
{
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateStockMovementCommand command)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        return Respond(await Mediator.Send(command));
    }

    [HttpPut("update")]
    public async Task<IActionResult> Update([FromBody] UpdateStockMovementCommand command)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        return Respond(await Mediator.Send(command));
    }

    [HttpDelete("delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => Respond(await Mediator.Send(new DeleteStockMovementCommand { Id = id }));

    [HttpGet("get-by-id/{id:int}")]
    public async Task<IActionResult> GetById(int id)
        => Respond(await Mediator.Send(new GetStockMovementByIdQuery { Id = id }));

    [HttpGet("get-all")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? warehouseId = null,
        [FromQuery] int? productId = null,
        [FromQuery] Domain.Enums.StockMovementType? movementType = null)
        => Respond(await Mediator.Send(new GetAllStockMovementsQuery
        {
            WarehouseId = warehouseId,
            ProductId = productId,
            MovementType = movementType
        }));

    [HttpGet("get-all-with-pagination")]
    public async Task<IActionResult> GetAllWithPagination(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] int? warehouseId = null,
        [FromQuery] int? productId = null,
        [FromQuery] string? searchQuery = null)
        => Respond(await Mediator.Send(new GetAllStockMovementsWithPaginationQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            WarehouseId = warehouseId,
            ProductId = productId,
            SearchQuery = searchQuery
        }));
}
