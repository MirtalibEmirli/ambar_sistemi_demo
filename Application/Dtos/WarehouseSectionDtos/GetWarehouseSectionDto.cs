namespace Application.Dtos.WarehouseSectionDtos;

/// <summary>
/// Read model for a warehouse section, returned by every warehouse section endpoint.
/// </summary>
public class GetWarehouseSectionDto
{
    public int Id { get; set; }
    public int WarehouseId { get; set; }
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? LastModifiedDate { get; set; }
}
