using Domain.Common.Entities;

namespace Domain.Entities;

/// <summary>
/// A stock-keeping product (multilingual names, unique code and optional barcode).
/// </summary>
public class Product : BaseAuditedEntity<int>
{
    public string NameAz { get; set; } = default!;
    public string? NameEn { get; set; }
    public string? NameRu { get; set; }
    public string Code { get; set; } = default!;
    public string? Barcode { get; set; }
    public int ProductCategoryId { get; set; }
    public int UnitId { get; set; }
    public bool IsActive { get; set; } = true;

    public ProductCategory? ProductCategory { get; set; }
    public Unit? Unit { get; set; }
    public ICollection<Stock> Stocks { get; set; } = new List<Stock>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
}
