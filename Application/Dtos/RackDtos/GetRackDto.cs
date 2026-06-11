namespace Application.Dtos.RackDtos;

/// <summary>
/// Read model for a rack, returned by every rack endpoint.
/// </summary>
public class GetRackDto
{
    public int Id { get; set; }
    public int WarehouseSectionId { get; set; }
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? LastModifiedDate { get; set; }
}
