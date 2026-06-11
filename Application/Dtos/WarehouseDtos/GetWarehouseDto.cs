namespace Application.Dtos.WarehouseDtos;

/// <summary>
/// Read model for a warehouse, returned by every warehouse endpoint.
/// </summary>
public class GetWarehouseDto
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public string? Address { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? LastModifiedDate { get; set; }
}
