using Domain.Common.Entities;
using Domain.Enums;

namespace Domain.Entities;

/// <summary>
/// An immutable ledger entry describing a quantity change for a product
/// in a warehouse (in / out / transfer / adjustment / return).
/// </summary>
public class StockMovement : BaseAuditedEntity<int>
{
    public int WarehouseId { get; set; }
    public int ProductId { get; set; }
    public int? SupplierId { get; set; }
    public decimal Quantity { get; set; }
    public StockMovementType MovementType { get; set; }
    public string? DocumentNo { get; set; }
    public string? Note { get; set; }
    public DateTime MovementDate { get; set; }

    public Warehouse? Warehouse { get; set; }
    public Product? Product { get; set; }
    public Supplier? Supplier { get; set; }
}
