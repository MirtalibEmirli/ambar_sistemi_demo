namespace Application.Dtos.ShelfDtos;

/// <summary>
/// Read model for a shelf, returned by every shelf endpoint.
/// </summary>
public class GetShelfDto
{
    public int Id { get; set; }
    public int RackId { get; set; }
    public string Name { get; set; } = default!;
    public string Code { get; set; } = default!;
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? LastModifiedDate { get; set; }
}
