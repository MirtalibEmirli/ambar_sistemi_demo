using Domain.Common.Entities;

namespace Domain.Entities;

/// <summary>
/// The leaf of the physical hierarchy: a shelf located on a <see cref="Rack"/>.
/// </summary>
public class Shelf : BaseAuditedEntity<int>
{
    public int RackId { get; set; }
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public bool IsActive { get; set; } = true;

    public Rack? Rack { get; set; }
}
