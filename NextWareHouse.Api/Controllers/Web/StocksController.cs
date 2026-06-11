using Application.Features.Commands.StockCommands;
using Application.Features.Queries.StockQueries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NextWareHouse.Api.Controllers.Base;

namespace NextWareHouse.Api.Controllers.Web;

[Authorize]
public class StocksController : BaseApiController
{
    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] CreateStockCommand command)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        return Respond(await Mediator.Send(command));
    }

    [HttpPut("update")]
    public async Task<IActionResult> Update([FromBody] UpdateStockCommand command)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        return Respond(await Mediator.Send(command));
    }

    [HttpDelete("delete/{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => Respond(await Mediator.Send(new DeleteStockCommand { Id = id }));

    [HttpGet("get-by-id/{id:int}")]
    public async Task<IActionResult> GetById(int id)
        => Respond(await Mediator.Send(new GetStockByIdQuery { Id = id }));

    [HttpGet("get-all")]
    public async Task<IActionResult> GetAll(
        [FromQuery] int? warehouseId = null,
        [FromQuery] int? productId = null)
        => Respond(await Mediator.Send(new GetAllStocksQuery
        {
            WarehouseId = warehouseId,
            ProductId = productId
        }));

    [HttpGet("get-all-with-pagination")]
    public async Task<IActionResult> GetAllWithPagination(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] int? warehouseId = null,
        [FromQuery] int? productId = null)
        => Respond(await Mediator.Send(new GetAllStocksWithPaginationQuery
        {
            PageNumber = pageNumber,
            PageSize = pageSize,
            WarehouseId = warehouseId,
            ProductId = productId
        }));
}
