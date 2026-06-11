using Domain.Enums;

namespace Application.Dtos.StockMovementDtos;

/// <summary>
/// Read model for a stock movement, returned by every stock movement endpoint.
/// </summary>
public class GetStockMovementDto
{
    public int Id { get; set; }
    public int WarehouseId { get; set; }
    public int ProductId { get; set; }
    public int? SupplierId { get; set; }
    public decimal Quantity { get; set; }
    public StockMovementType MovementType { get; set; }
    public string? DocumentNo { get; set; }
    public string? Note { get; set; }
    public DateTime MovementDate { get; set; }
    public DateTime CreatedDate { get; set; }
}
