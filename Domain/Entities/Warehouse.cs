using Domain.Common.Entities;

namespace Domain.Entities;

/// <summary>
/// Root of the physical hierarchy: Warehouse → Section → Rack → Shelf.
/// </summary>
public class Warehouse : BaseAuditedEntity<int>
{
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<WarehouseSection> Sections { get; set; } = new List<WarehouseSection>();
    public ICollection<Stock> Stocks { get; set; } = new List<Stock>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
}
