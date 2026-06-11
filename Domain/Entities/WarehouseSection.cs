using Domain.Common.Entities;

namespace Domain.Entities;

/// <summary>
/// A logical/physical section inside a warehouse. Owns a set of racks.
/// </summary>
public class WarehouseSection : BaseAuditedEntity<int>
{
    public int WarehouseId { get; set; }
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public bool IsActive { get; set; } = true;

    public Warehouse? Warehouse { get; set; }
    public ICollection<Rack> Racks { get; set; } = new List<Rack>();
}
