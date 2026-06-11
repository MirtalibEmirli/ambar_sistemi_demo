using Domain.Common.Entities;

namespace Domain.Entities;

/// <summary>
/// A goods supplier referenced by inbound stock movements.
/// </summary>
public class Supplier : BaseAuditedEntity<int>
{
    public string Name { get; set; } = default!;
    public string? TaxNumber { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
}
