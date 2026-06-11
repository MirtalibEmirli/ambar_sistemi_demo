namespace Application.Dtos.ProductCategoryDtos;

/// <summary>
/// Read model for a product category, returned by every product category endpoint.
/// </summary>
public class GetProductCategoryDto
{
    public int Id { get; set; }
    public string NameAz { get; set; } = default!;
    public string? NameEn { get; set; }
    public string? NameRu { get; set; }
    public int? ParentId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? LastModifiedDate { get; set; }
}
