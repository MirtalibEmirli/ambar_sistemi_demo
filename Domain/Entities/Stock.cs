using Domain.Common.Entities;

namespace Domain.Entities;

/// <summary>
/// Current on-hand quantity of a product in a specific warehouse.
/// Unique per (WarehouseId, ProductId).
/// </summary>
public class Stock : BaseAuditedEntity<int>
{
    public int WarehouseId { get; set; }
    public int ProductId { get; set; }
    public decimal Quantity { get; set; }
    public decimal? MinimumQuantity { get; set; }
    public decimal? MaximumQuantity { get; set; }

    public Warehouse? Warehouse { get; set; }
    public Product? Product { get; set; }
}
