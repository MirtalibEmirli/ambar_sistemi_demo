namespace Application.Dtos.UnitDtos;

/// <summary>
/// Read model for a unit, returned by every unit endpoint.
/// </summary>
public class GetUnitDto
{
    public int Id { get; set; }
    public string NameAz { get; set; } = default!;
    public string? NameEn { get; set; }
    public string? NameRu { get; set; }
    public string? ShortName { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? LastModifiedDate { get; set; }
}
