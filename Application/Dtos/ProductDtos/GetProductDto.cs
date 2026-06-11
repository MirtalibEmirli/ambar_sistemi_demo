namespace Application.Dtos.ProductDtos;

/// <summary>
/// Read model for a product, returned by every product endpoint.
/// </summary>
public class GetProductDto
{
    public int Id { get; set; }
    public string NameAz { get; set; } = default!;
    public string? NameEn { get; set; }
    public string? NameRu { get; set; }
    public string Code { get; set; } = default!;
    public string? Barcode { get; set; }
    public int ProductCategoryId { get; set; }
    public int UnitId { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? LastModifiedDate { get; set; }
}
