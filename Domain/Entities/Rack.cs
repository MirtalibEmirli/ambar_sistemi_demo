using Domain.Common.Entities;

namespace Domain.Entities;

/// <summary>
/// A storage rack that belongs to a <see cref="WarehouseSection"/> and holds shelves.
/// </summary>
public class Rack : BaseAuditedEntity<int>
{
    public int WarehouseSectionId { get; set; }
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public bool IsActive { get; set; } = true;

    public WarehouseSection? WarehouseSection { get; set; }
    public ICollection<Shelf> Shelves { get; set; } = new List<Shelf>();
}
